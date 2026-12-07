using System.Collections.Concurrent;
using TetrisSquared.Tetris;

namespace TetrisSquared.UI;
static class Manager
{
    private static readonly Dictionary<Guid, UIX?> screens = [];
    private static readonly BlockingCollection<char> mixedInput = new();
    private static readonly TextReader mixedInputReader = new MergedInputReader();
    private static readonly object screenInputLock = new();
    private static readonly char[] screenInputBuffer = new char[1];
    private static int nextInputScreenIndex;
    public static TextReader Input => mixedInputReader;

    static Manager()
    {
        StartInputPump(Console.In, "program stdin");
    }

    private static UIX? GetScreen(Guid id, bool exceptionOnInvalid = true)
    {
        UIX? screen;
        lock (screens)
        {
            if (!screens.TryGetValue(id, out screen) || screen == null)
            {
                if (exceptionOnInvalid)
                    throw new KeyNotFoundException($"Screen ID {id} does not exist or has been destroyed.");
                return null;
            }
        }

        if (screen != null && !screen.Alive() && exceptionOnInvalid)
            throw new InvalidOperationException($"Screen {id} is not alive.");
        return screen;
    }
    public static Guid AddScreen(UIX? screen = null)
    {
        screen ??= Pickers.UI.GetItemInstance() ?? throw new InvalidOperationException("Failed to get a UI instance.");
        if (!screen.Create())
            throw new InvalidOperationException($"Failed to create screen: {screen.name} from {screen.GetType().Namespace}");
        lock (screens)
        {
            Guid id;
            do
            {
                id = Guid.NewGuid();
            } while (!screens.TryAdd(id, screen));
            return id;
        }
    }

    private static void StartInputPump(TextReader source, string sourceName)
    {
        Task task = Task.Run(() => PumpInputAsync(source));
        _ = task.ContinueWith(
            failedTask => Console.Error.WriteLine($"Failed to read {sourceName}: {failedTask.Exception}"),
            CancellationToken.None,
            TaskContinuationOptions.OnlyOnFaulted,
            TaskScheduler.Default);
    }

    private static async Task PumpInputAsync(TextReader source)
    {
        char[] buffer = new char[1024];
        while (true)
        {
            int charsRead = await source.ReadAsync(buffer.AsMemory());
            if (charsRead == 0)
                return;

            for (int i = 0; i < charsRead; i++)
                mixedInput.Add(buffer[i]);
        }
    }

    private static int ReadInputCharacter()
    {
        while (true)
        {
            if (mixedInput.TryTake(out char value))
                return value;

            bool hasScreenInputs;
            lock (screenInputLock)
            {
                if (mixedInput.TryTake(out value))
                    return value;

                KeyValuePair<Guid, UIX?>[] currentScreens;
                lock (screens)
                    currentScreens = screens.ToArray();

                hasScreenInputs = false;
                if (currentScreens.Length > 0)
                {
                    int startIndex = nextInputScreenIndex % currentScreens.Length;
                    for (int offset = 0; offset < currentScreens.Length; offset++)
                    {
                        int index = (startIndex + offset) % currentScreens.Length;
                        UIX? screen = currentScreens[index].Value;
                        if (screen?.Input is not { } input || !screen.Alive())
                            continue;

                        hasScreenInputs = true;
                        using CancellationTokenSource pollCancellation = new();
                        pollCancellation.CancelAfter(TimeSpan.FromMilliseconds(2));
                        try
                        {
                            int charsRead = input.ReadAsync(
                                screenInputBuffer.AsMemory(),
                                pollCancellation.Token).AsTask().GetAwaiter().GetResult();
                            if (charsRead > 0)
                            {
                                nextInputScreenIndex = (index + 1) % currentScreens.Length;
                                return screenInputBuffer[0];
                            }
                        }
                        catch (OperationCanceledException) when (pollCancellation.IsCancellationRequested){}
                    }
                    nextInputScreenIndex = (startIndex + 1) % currentScreens.Length;
                }
            }

            if (!hasScreenInputs)
                Thread.Sleep(10);
        }
    }

    private sealed class MergedInputReader : TextReader
    {
        public override int Read() => ReadInputCharacter();

        public override int Read(char[] buffer, int index, int count)
        {
            ArgumentNullException.ThrowIfNull(buffer);
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            if (index > buffer.Length - count)
                throw new ArgumentException("The buffer range is invalid.");
            if (count == 0)
                return 0;

            buffer[index] = (char)ReadInputCharacter();
            return 1;
        }
    }

    public static Actions GetActions(Guid id)
    {
        UIX screen = GetScreen(id) ?? throw new InvalidOperationException("screen getter failed.");
        return screen.Actions;
    }
    public static bool Draw(Guid id, IDrawable source, int x, int y)
    {
        Console.WriteLine($"Drawing to screen {id} at ({x}, {y}) with source: {source.GetType().Name}");
        if (source.IsRecursive)
        {
            bool result = true;
            foreach (var (dx, dy, nested) in source.GetChildren())
            {
                result = Draw(id, nested, x + dx, y + dy);
            }
            return result;
        }
        UIX screen = GetScreen(id) ?? throw new InvalidOperationException("screen getter failed.");
        if (screen.CanUsePixelMap && source.CanPixelMap)
            return screen.Draw(source.AsPixelMap(), x, y);
        else
            return screen.Draw(source.AsChar(), x, y);
    }
    /**
        return true when screen nolonger alive or does not exist.
    */
    public static bool Destroy(Guid id)
    {
        UIX? screen = GetScreen(id, false);
        if (screen == null)
            return true;
        lock (screenInputLock)
        {
            if (!screen.Destroy())
                return false;
            if (screen.Alive())
                return false;
            lock (screens)
                screens[id] = null;
            return true;
        }
    }
}