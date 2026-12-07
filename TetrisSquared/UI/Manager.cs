using System.Collections.Concurrent;
using TetrisSquared.Tetris;

namespace TetrisSquared.UI;
static class Manager
{
    private static readonly Dictionary<Guid, UIX?> screens = [];
    private static readonly Dictionary<Guid, (CancellationTokenSource Cancellation, Task Task)> screenInputPumps = [];
    private static readonly BlockingCollection<char> mixedInput = new();
    private static readonly TextReader mixedInputReader = new MergedInputReader();
    private static readonly object screenInputLock = new();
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
        lock (screenInputLock)
        {
            lock (screens)
            {
                Guid id;
                do
                {
                    id = Guid.NewGuid();
                } while (!screens.TryAdd(id, screen));
                StartScreenInputPump(id, screen);
                return id;
            }
        }
    }

    private static void StartScreenInputPump(Guid id, UIX screen)
    {
        if (screen.Input is not { } input)
            return;

        CancellationTokenSource cancellation = new();
        Task task = StartInputPump(input, $"screen {id}", cancellation.Token);
        screenInputPumps.Add(id, (cancellation, task));
    }

    private static Task StartInputPump(TextReader source, string sourceName, CancellationToken cancellationToken = default)
    {
        Task task = Task.Run(() => PumpInputAsync(source, cancellationToken));
        _ = task.ContinueWith(
            failedTask => Console.Error.WriteLine($"Failed to read {sourceName}: {failedTask.Exception}"),
            CancellationToken.None,
            TaskContinuationOptions.OnlyOnFaulted,
            TaskScheduler.Default);
        return task;
    }

    private static async Task PumpInputAsync(TextReader source, CancellationToken cancellationToken)
    {
        char[] buffer = new char[1024];
        try
        {
            while (true)
            {
                int charsRead = await source.ReadAsync(buffer.AsMemory(), cancellationToken);
                if (charsRead == 0)
                    return;

                for (int i = 0; i < charsRead; i++)
                    mixedInput.Add(buffer[i]);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { }
    }

    private sealed class MergedInputReader : TextReader
    {
        public override int Read() => mixedInput.Take();

        public override int Read(char[] buffer, int index, int count)
        {
            ArgumentNullException.ThrowIfNull(buffer);
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            if (index > buffer.Length - count)
                throw new ArgumentException("The buffer range is invalid.");
            if (count == 0)
                return 0;

            buffer[index] = (char)Read();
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
            if (screenInputPumps.Remove(id, out var pump))
            {
                pump.Cancellation.Cancel();
                try
                {
                    pump.Task.GetAwaiter().GetResult();
                }
                finally
                {
                    pump.Cancellation.Dispose();
                }
            }

            bool destroyed = false;
            try
            {
                destroyed = screen.Destroy() && !screen.Alive();
            }
            finally
            {
                if (!destroyed && screen.Alive())
                    StartScreenInputPump(id, screen);
            }
            if (!destroyed)
                return false;
            lock (screens)
                screens[id] = null;
            return true;
        }
    }
}