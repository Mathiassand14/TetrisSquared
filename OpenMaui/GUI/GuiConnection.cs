using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using TetrisSquared.UI;

namespace OpenMaui.GUI;

internal sealed class GuiConnection : IDisposable
{
    private readonly TcpClient client = new();
    private readonly CancellationTokenSource stop = new();
    private readonly Channel<GuiAction> pendingActions = Channel.CreateUnbounded<GuiAction>(
        new UnboundedChannelOptions { SingleReader = true, SingleWriter = true });
    private readonly string token;
    private int disposed;
    public Actions Actions { get; } = new();
    public int Width { get; }
    public int Height { get; }
    public bool Keyboard { get; }

    private GuiConnection(int port, string token, int width, int height, bool keyboard)
    {
        this.token = token;
        Width = width;
        Height = height;
        Keyboard = keyboard;
        using CancellationTokenSource startup = new(TimeSpan.FromSeconds(20));
        bool connected = false;
        try
        {
            client.ConnectAsync(IPAddress.Loopback, port, startup.Token).AsTask().GetAwaiter().GetResult();
            connected = true;
        }
        finally
        {
            if (!connected)
            {
                client.Dispose();
                stop.Dispose();
            }
        }
        client.NoDelay = true;
        Actions.Left += fine => Queue(fine ? GuiAction.FineLeft : GuiAction.Left);
        Actions.Right += fine => Queue(fine ? GuiAction.FineRight : GuiAction.Right);
        Actions.Down += fine => Queue(fine ? GuiAction.FineDown : GuiAction.Down);
        Actions.RotateLeft += () => Queue(GuiAction.RotateLeft);
        Actions.RotateRight += () => Queue(GuiAction.RotateRight);
        Actions.Hold += () => Queue(GuiAction.Hold);
        Actions.Drop += () => Queue(GuiAction.Drop);
        Actions.PlaceHere += () => Queue(GuiAction.Place);
        Actions.Pause += () => Queue(GuiAction.Pause);
        Actions.Save += () => Queue(GuiAction.Save);
        Actions.Load += () => Queue(GuiAction.Load);
        Actions.Quit += () => Queue(GuiAction.Quit);
    }

    public static GuiConnection? FromArguments(string[] args)
    {
        if (args.Length == 0 || args[0] != "--tetris-port")
            return null;
        if ((args.Length != 8 && (args.Length != 9 || args[8] != "--keyboard")) ||
            args[2] != "--tetris-token" || args[4] != "--width" || args[6] != "--height" ||
            !int.TryParse(args[1], CultureInfo.InvariantCulture, out int port) || port is < 1 or > 65535 ||
            !Guid.TryParseExact(args[3], "N", out _) ||
            !int.TryParse(args[5], CultureInfo.InvariantCulture, out int width) || width <= 0 ||
            !int.TryParse(args[7], CultureInfo.InvariantCulture, out int height) || height <= 0)
            throw new ArgumentException("Expected --tetris-port PORT --tetris-token TOKEN --width COLUMNS --height ROWS [--keyboard].");
        return new(port, args[3], width, height, args.Length == 9);
    }

    private void Queue(GuiAction action)
    {
        if (!pendingActions.Writer.TryWrite(action))
            throw new InvalidOperationException("The OpenMaui input connection has closed.");
    }

    public async Task RunAsync(MainPage page)
    {
        NetworkStream stream = client.GetStream();
        using StreamReader reader = new(stream, Encoding.UTF8, false, 4096, leaveOpen: true);
        using StreamWriter writer = new(stream, new UTF8Encoding(false), 4096, leaveOpen: true) { AutoFlush = true };
        await writer.WriteLineAsync($"ready:{token}".AsMemory(), stop.Token);
        try
        {
            await Task.WhenAll(ReceiveFramesAsync(reader, page), SendActionsAsync(writer));
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
        catch (IOException) when (stop.IsCancellationRequested) { }
        catch (ObjectDisposedException) when (stop.IsCancellationRequested) { }
        finally
        {
            try
            {
                await page.Dispatcher.DispatchAsync(page.StopKeyboardInput);
            }
            finally
            {
                Dispose();
                stop.Dispose();
            }
        }
    }

    private async Task ReceiveFramesAsync(StreamReader reader, MainPage page)
    {
        try
        {
            while (await reader.ReadLineAsync(stop.Token) is { } line)
            {
                BoardFrame frame = JsonSerializer.Deserialize<BoardFrame>(line)
                    ?? throw new InvalidDataException("Received an empty OpenMaui frame.");
                await page.Dispatcher.DispatchAsync(() => page.ApplyFrame(frame));
            }
        }
        finally { stop.Cancel(); }
    }

    private async Task SendActionsAsync(StreamWriter writer)
    {
        try
        {
            await foreach (GuiAction action in pendingActions.Reader.ReadAllAsync(stop.Token))
                await writer.WriteLineAsync(JsonSerializer.Serialize(action).AsMemory(), stop.Token);
        }
        finally { stop.Cancel(); }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref disposed, 1) != 0)
            return;
        stop.Cancel();
        pendingActions.Writer.TryComplete();
        client.Dispose();
    }
}
