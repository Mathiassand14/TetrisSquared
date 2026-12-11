using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using TetrisSquared.Tetris;
using TetrisSquared.UI;

namespace DLL_Extensions.UI;

public sealed class UI_example : IUI
{
    private const int InputBufferSize = 64;
    private const int MaxActionLength = 32;
    private readonly Func<CancellationToken, Task<ITerminal>> openTerminal;
    private ITerminal? terminal;
    private CancellationTokenSource? inputStop;
    private Task? inputWatcher;

    public string Name => "TUI_example";
    public bool Alive
    {
        get
        {
            if (inputWatcher is { IsFaulted: true })
                inputWatcher.GetAwaiter().GetResult();
            return terminal?.IsAlive == true;
        }
    }

    public UI_example() : this(OpenTerminalAsync) { }

    internal UI_example(Func<CancellationToken, Task<ITerminal>> openTerminal)
    {
        ArgumentNullException.ThrowIfNull(openTerminal);
        this.openTerminal = openTerminal;
    }

    public bool Create(Actions actions, int width = -1, int height = -1)
    {
        ArgumentNullException.ThrowIfNull(actions);
        if (terminal is not null)
            return false;

        terminal = openTerminal(CancellationToken.None).GetAwaiter().GetResult();
        inputStop = new CancellationTokenSource();
        inputWatcher = WatchTerminalInputAsync(terminal, actions, inputStop.Token);
        return true;
    }

    private static async Task<ITerminal> OpenTerminalAsync(CancellationToken token) =>
        await TerminalConnection.OpenAsync(token);

    public bool Draw(Render render)
    {
        if (!Alive || terminal is null)
            return false;

        terminal.Out.Write(TerminalRenderer.BuildFrame(render));
        terminal.Out.Flush();
        return true;
    }

    public bool Destroy()
    {
        ITerminal? current = terminal;
        if (current is null)
            return true;

        CancellationTokenSource? stop = inputStop;
        try
        {
            stop?.Cancel();
            if (inputWatcher is not null)
            {
                try { inputWatcher.GetAwaiter().GetResult(); }
                catch (OperationCanceledException) when (stop?.IsCancellationRequested == true) { }
            }
        }
        finally
        {
            try { current.DisposeAsync().AsTask().GetAwaiter().GetResult(); }
            finally
            {
                stop?.Dispose();
                inputStop = null;
                inputWatcher = null;
                terminal = null;
            }
        }
        return true;
    }

    private static async Task WatchTerminalInputAsync(
        ITerminal terminal,
        Actions actions,
        CancellationToken token)
    {
        char[] buffer = new char[InputBufferSize];
        StringBuilder pendingAction = new();
        while (terminal.IsAlive)
        {
            int count = await terminal.Input.ReadAsync(buffer.AsMemory(), token);
            if (count == 0)
                return;

            for (int i = 0; i < count; i++)
            {
                char character = buffer[i];
                if (character == '\n')
                {
                    DispatchAction(pendingAction.ToString(), actions);
                    pendingAction.Clear();
                }
                else if (character != '\r')
                {
                    if (pendingAction.Length >= MaxActionLength)
                        throw new InvalidDataException("Terminal action is too long.");
                    pendingAction.Append(character);
                }
            }
        }
    }

    private static void DispatchAction(string action, Actions actions)
    {
        switch (action)
        {
            case "drop": actions.TriggerDrop(); break;
            case "place_here": actions.TriggerPlaceHere(); break;
            case "hold": actions.TriggerHold(); break;
            case "pause": actions.TriggerPause(); break;
            case "quit": actions.TriggerQuit(); break;
            case "save": actions.TriggerSave(); break;
            case "load": actions.TriggerLoad(); break;
            case "rotate_right": actions.TriggerRotateRight(); break;
            case "rotate_left": actions.TriggerRotateLeft(); break;
            case "down": actions.TriggerDown(); break;
            case "fine_down": actions.TriggerDown(fineMovement: true); break;
            case "right": actions.TriggerRight(); break;
            case "fine_right": actions.TriggerRight(fineMovement: true); break;
            case "left": actions.TriggerLeft(); break;
            case "fine_left": actions.TriggerLeft(fineMovement: true); break;
            default: throw new InvalidDataException($"Unknown terminal action '{action}'.");
        }
    }
}

internal static class TerminalRenderer
{
    public static StringWriter BuildFrame(Render render)
    {
        StringWriter output = new StringWriter();
        output.Write("\x1b[2J\x1b[H");
        DrawBoard(output, render);
        return output;
    }

    private static void DrawBoard(TextWriter output, Render render)
    {
        IBlock?[,] blocks = render.Blocks;
        // Board arrays use [x, y]; the 2D memory wrapper names those axes Height and Width.
        for (int x = 0; x < blocks.GetLength(0); x++)
        {
            for (int y = 0; y < blocks.GetLength(1); y++)
            {
                IBlock? block = blocks[x, y];
                if (block != null)
                    DrawCharacter(output, block.AsChar(), x, y);
            }
        }
    }

    private static void DrawCharacter(TextWriter output, FormatedChar character, int x, int y)
    {
        output.Write($"\x1b[{y + 1};{x + 1}H{FormatedChar.AnsiFormatted_R(character)}");
    }
}

internal interface ITerminal : IAsyncDisposable
{
    bool IsAlive { get; }
    TextWriter Out { get; }
    TextReader Input { get; }
}

internal sealed class TerminalConnection : ITerminal
{
    private const int StreamBufferSize = 1024;
    private static readonly TimeSpan ConnectionTimeout = TimeSpan.FromSeconds(15);
    private readonly TcpListener _listener;
    private readonly TcpClient _client;
    private readonly NetworkStream _networkStream;
    private volatile bool isAlive;
    public bool IsAlive => isAlive;
    public TextWriter Out { get; }
    public TextReader Input { get; }

    private TerminalConnection(TcpListener listener, TcpClient client, NetworkStream networkStream)
    {
        _listener = listener;
        _client = client;
        _networkStream = networkStream;
        Out = new StreamWriter(
            networkStream,
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            bufferSize: StreamBufferSize,
            leaveOpen: true)
        {
            AutoFlush = true
        };
        Input = new TerminalInputReader(networkStream, () => isAlive = false);
        Out.WriteLine("Terminal connected.");
        isAlive = true;
    }

    private sealed class TerminalInputReader(
        NetworkStream networkStream,
        Action onDisconnect) : TextReader
    {
        // A concrete StreamReader uses cancellable stream reads rather than the subclass fallback.
        private readonly StreamReader reader = new(
            networkStream,
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            detectEncodingFromByteOrderMarks: false,
            bufferSize: StreamBufferSize,
            leaveOpen: true);

        public override async ValueTask<int> ReadAsync(
            Memory<char> buffer,
            CancellationToken cancellationToken = default)
        {
            int charsRead = await reader.ReadAsync(buffer, cancellationToken);
            if (charsRead == 0)
                onDisconnect();
            return charsRead;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                reader.Dispose();
            base.Dispose(disposing);
        }
    }

    public static async Task<TerminalConnection> OpenAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        TcpListener listener = new(IPAddress.Loopback, 0);
        TcpClient? client = null;
        try
        {
            listener.Start();
            TerminalLauncher.Launch(((IPEndPoint)listener.LocalEndpoint).Port);
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(ConnectionTimeout);
            client = await listener.AcceptTcpClientAsync(timeout.Token);
            client.NoDelay = true;
            return new TerminalConnection(listener, client, client.GetStream());
        }
        catch
        {
            client?.Dispose();
            listener.Stop();
            throw;
        }
    }
    public async ValueTask DisposeAsync()
    {
        isAlive = false;
        try
        {
            // Close the socket before disposing buffered writers so shutdown cannot block on a final flush.
            _networkStream.Dispose();
            Input.Dispose();
            try { await Out.DisposeAsync(); }
            catch (IOException) { /* A disconnected terminal cannot flush its final output. */ }
            catch (ObjectDisposedException) { }
        }
        finally
        {
            _client.Dispose();
            _listener.Stop();
        }
    }
}


internal static class TerminalLauncher
{
    private const string ScriptResource = "DLL_Extensions.UI.terminal-client.py";
    public static void Launch(int port)
    {
        string script = LoadPythonScript();
        if (OperatingSystem.IsWindows())
            LaunchWindows(script, port);
        else if (OperatingSystem.IsLinux())
            LaunchLinux(script, port);
        else
            throw new PlatformNotSupportedException("Only Windows and Linux are supported.");
    }

    private static void LaunchWindows(string script, int port)
    {
        string escaped = script.Replace("'", "''");
        string command = "$pythonScript = '" + escaped + "'; " +
            "if (Get-Command py -ErrorAction SilentlyContinue) { " +
            $"py -3 -c $pythonScript {port} }} else {{ python -c $pythonScript {port} }}";
        ProcessStartInfo start = new() { FileName = "powershell.exe", UseShellExecute = true };
        start.ArgumentList.Add("-NoExit");
        start.ArgumentList.Add("-Command");
        start.ArgumentList.Add(command);
        Process.Start(start);
    }

    private static void LaunchLinux(string script, int port)
    {
        string command = $"python3 -c {EscapePosix(script)} {port}";
        foreach (var (fileName, arguments) in LinuxCandidates(command))
            if (TryStart(fileName, arguments))
                return;
        throw new PlatformNotSupportedException("No supported Linux terminal emulator found.");
    }

    private static (string FileName, string[] Arguments)[] LinuxCandidates(string command) =>
    [
        ("x-terminal-emulator", ["-e", "bash", "-c", command]),
        ("gnome-terminal", ["--", "bash", "-c", command]),
        ("konsole", ["-e", "bash", "-c", command]),
        ("xfce4-terminal", ["-e", "bash", "-c", command]),
        ("xterm", ["-e", "bash", "-c", command])
    ];

    private static bool TryStart(string fileName, IEnumerable<string> arguments)
    {
        try
        {
            ProcessStartInfo start = new() { FileName = fileName, UseShellExecute = false };
            foreach (string argument in arguments)
                start.ArgumentList.Add(argument);
            return Process.Start(start) != null;
        }
        catch
        {
            return false;
        }
    }

    private static string EscapePosix(string value) =>
        "'" + value.Replace("'", "'\\''") + "'";

    internal static string LoadPythonScript()
    {
        using Stream script = typeof(TerminalLauncher).Assembly.GetManifestResourceStream(ScriptResource)
            ?? throw new InvalidOperationException($"Embedded terminal client '{ScriptResource}' is missing.");
        using var reader = new StreamReader(script, Encoding.UTF8);
        return reader.ReadToEnd();
    }
}
