// using System.Collections.Concurrent;
// using System.Diagnostics;
// using System.Net;
// using System.Net.Sockets;
// using System.Text;
// using TetrisSquared.Tetris;
// using TetrisSquared.UI;

// namespace DLL_Extensions.UI;

// public sealed class UI_example : IUI
// {
//     private const int InputBufferSize = 64;
//     private static readonly TimeSpan FrameInterval = TimeSpan.FromMilliseconds(33);
//     private readonly Func<CancellationToken, Task<ITerminal>> openTerminal;
//     private int running;

//     public string Name => "TUI_example";

//     public UI_example() : this(OpenTerminalAsync) { }

//     internal UI_example(Func<CancellationToken, Task<ITerminal>> openTerminal)
//     {
//         ArgumentNullException.ThrowIfNull(openTerminal);
//         this.openTerminal = openTerminal;
//     }

//     public async Task RunAsync(
//         Func<Render> getRender,
//         ConcurrentQueue<Action> actionQueue,
//         CancellationToken cancellationToken)
//     {
//         ArgumentNullException.ThrowIfNull(getRender);
//         ArgumentNullException.ThrowIfNull(actionQueue);
//         // Game-command bindings come next; only the logic loop consumes actionQueue.
//         cancellationToken.ThrowIfCancellationRequested();
//         if (Interlocked.Exchange(ref running, 1) != 0)
//             throw new InvalidOperationException("This UI is already running.");
//         try
//         {
//             await using ITerminal terminal = await openTerminal(cancellationToken);
//             await RunLoopsAsync(terminal, getRender, cancellationToken);
//         }
//         finally
//         {
//             Volatile.Write(ref running, 0);
//         }
//     }

//     private static async Task<ITerminal> OpenTerminalAsync(CancellationToken token) =>
//         await TerminalConnection.OpenAsync(token);

//     private static async Task RunLoopsAsync(
//         ITerminal terminal,
//         Func<Render> getRender,
//         CancellationToken token)
//     {
//         using CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(token);
//         Task input = UntilStoppedAsync(() => WatchTerminalClosureAsync(terminal, stop.Token), stop.Token);
//         Task rendering = UntilStoppedAsync(() => RenderLoopAsync(terminal, getRender, stop.Token), stop.Token);
//         await Task.WhenAny(input, rendering);
//         try { await stop.CancelAsync(); }
//         finally { await Task.WhenAll(input, rendering); }
//     }

//     private static async Task UntilStoppedAsync(Func<Task> run, CancellationToken stop)
//     {
//         try { await run(); }
//         catch (OperationCanceledException exception)
//             when (stop.IsCancellationRequested && exception.CancellationToken == stop) { }
//     }

//     private static async Task WatchTerminalClosureAsync(ITerminal terminal, CancellationToken token)
//     {
//         char[] buffer = new char[InputBufferSize];
//         while (terminal.IsAlive)
//         {
//             int count = await terminal.Input.ReadAsync(buffer.AsMemory(), token);
//             if (count == 0)
//                 return;
//         }
//     }

//     private static async Task RenderLoopAsync(
//         ITerminal terminal,
//         Func<Render> getRender,
//         CancellationToken token)
//     {
//         while (terminal.IsAlive)
//         {
//             token.ThrowIfCancellationRequested();
//             string frame = TerminalRenderer.BuildFrame(getRender());
//             await terminal.Out.WriteAsync(frame.AsMemory(), token);
//             await terminal.Out.FlushAsync(token);
//             await Task.Delay(FrameInterval, token);
//         }
//     }

// }

// internal static class TerminalRenderer
// {
//     public static string BuildFrame(Render render)
//     {
//         using var output = new StringWriter();
//         output.Write("\x1b[2J\x1b[H");
//         DrawBoard(output, render);
//         return output.ToString();
//     }

//     private static void DrawBoard(TextWriter output, Render render)
//     {
//         var blocks = render.Blocks.Span;
//         // Board arrays use [x, y]; the 2D memory wrapper names those axes Height and Width.
//         for (int x = 0; x < blocks.Height; x++)
//             for (int y = 0; y < blocks.Width; y++)
//                 if (blocks[x, y] is { } block)
//                     DrawDrawable(output, block, x, y);
//     }

//     private static void DrawDrawable(TextWriter output, IDrawable source, int x, int y)
//     {
//         if (source.IsRecursive)
//         {
//             foreach (var (dx, dy, child) in source.GetChildren())
//                 if (child is not null)
//                     DrawDrawable(output, child, x + dx, y + dy);
//         }
//         else
//         {
//             DrawCharacter(output, source.AsChar(), x, y);
//         }
//     }

//     private static void DrawCharacter(TextWriter output, FormatedChar character, int x, int y)
//     {
//         output.Write($"\x1b[{y + 1};{x + 1}H{FormatedChar.AnsiFormatted(character)}");
//     }
// }

// internal interface ITerminal : IAsyncDisposable
// {
//     bool IsAlive { get; }
//     TextWriter Out { get; }
//     TextReader Input { get; }
// }

// internal sealed class TerminalConnection : ITerminal
// {
//     private const int StreamBufferSize = 1024;
//     private static readonly TimeSpan ConnectionTimeout = TimeSpan.FromSeconds(15);
//     private readonly TcpListener _listener;
//     private readonly TcpClient _client;
//     private readonly NetworkStream _networkStream;
//     private volatile bool isAlive;
//     public bool IsAlive => isAlive;
//     public TextWriter Out { get; }
//     public TextReader Input { get; }

//     private TerminalConnection(TcpListener listener, TcpClient client, NetworkStream networkStream)
//     {
//         _listener = listener;
//         _client = client;
//         _networkStream = networkStream;
//         Out = new StreamWriter(
//             networkStream,
//             new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
//             bufferSize: StreamBufferSize,
//             leaveOpen: true)
//         {
//             AutoFlush = true
//         };
//         Input = new TerminalInputReader(networkStream, () => isAlive = false);
//         Out.WriteLine("Terminal connected.");
//         isAlive = true;
//     }

//     private sealed class TerminalInputReader(
//         NetworkStream networkStream,
//         Action onDisconnect) : StreamReader(
//             networkStream,
//             new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
//             detectEncodingFromByteOrderMarks: false,
//             bufferSize: StreamBufferSize,
//             leaveOpen: true)
//     {
//         public override async ValueTask<int> ReadAsync(
//             Memory<char> buffer,
//             CancellationToken cancellationToken = default)
//         {
//             int charsRead = await base.ReadAsync(buffer, cancellationToken);
//             if (charsRead == 0)
//                 onDisconnect();
//             return charsRead;
//         }
//     }

//     public static async Task<TerminalConnection> OpenAsync(CancellationToken cancellationToken = default)
//     {
//         cancellationToken.ThrowIfCancellationRequested();
//         TcpListener listener = new(IPAddress.Loopback, 0);
//         TcpClient? client = null;
//         try
//         {
//             listener.Start();
//             TerminalLauncher.Launch(((IPEndPoint)listener.LocalEndpoint).Port);
//             using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
//             timeout.CancelAfter(ConnectionTimeout);
//             client = await listener.AcceptTcpClientAsync(timeout.Token);
//             client.NoDelay = true;
//             return new TerminalConnection(listener, client, client.GetStream());
//         }
//         catch
//         {
//             client?.Dispose();
//             listener.Stop();
//             throw;
//         }
//     }
//     public async ValueTask DisposeAsync()
//     {
//         isAlive = false;
//         try
//         {
//             // Close the socket before disposing buffered writers so shutdown cannot block on a final flush.
//             _networkStream.Dispose();
//             Input.Dispose();
//             try { await Out.DisposeAsync(); }
//             catch (IOException) { /* A disconnected terminal cannot flush its final output. */ }
//             catch (ObjectDisposedException) { }
//         }
//         finally
//         {
//             _client.Dispose();
//             _listener.Stop();
//         }
//     }
// }


// internal static class TerminalLauncher
// {
//     private const string ScriptResource = "DLL_Extensions.UI.terminal-client.py";
//     public static void Launch(int port)
//     {
//         string script = LoadPythonScript();
//         if (OperatingSystem.IsWindows())
//             LaunchWindows(script, port);
//         else if (OperatingSystem.IsLinux())
//             LaunchLinux(script, port);
//         else
//             throw new PlatformNotSupportedException("Only Windows and Linux are supported.");
//     }

//     private static void LaunchWindows(string script, int port)
//     {
//         string escaped = script.Replace("'", "''");
//         string command = "$pythonScript = '" + escaped + "'; " +
//             "if (Get-Command py -ErrorAction SilentlyContinue) { " +
//             $"py -3 -c $pythonScript {port} }} else {{ python -c $pythonScript {port} }}";
//         ProcessStartInfo start = new() { FileName = "powershell.exe", UseShellExecute = true };
//         start.ArgumentList.Add("-NoExit");
//         start.ArgumentList.Add("-Command");
//         start.ArgumentList.Add(command);
//         Process.Start(start);
//     }

//     private static void LaunchLinux(string script, int port)
//     {
//         string command = $"python3 -c {EscapePosix(script)} {port}";
//         foreach (var (fileName, arguments) in LinuxCandidates(command))
//             if (TryStart(fileName, arguments))
//                 return;
//         throw new PlatformNotSupportedException("No supported Linux terminal emulator found.");
//     }

//     private static (string FileName, string[] Arguments)[] LinuxCandidates(string command) =>
//     [
//         ("x-terminal-emulator", ["-e", "bash", "-c", command]),
//         ("gnome-terminal", ["--", "bash", "-c", command]),
//         ("konsole", ["-e", "bash", "-c", command]),
//         ("xfce4-terminal", ["-e", "bash", "-c", command]),
//         ("xterm", ["-e", "bash", "-c", command])
//     ];

//     private static bool TryStart(string fileName, IEnumerable<string> arguments)
//     {
//         try
//         {
//             ProcessStartInfo start = new() { FileName = fileName, UseShellExecute = false };
//             foreach (string argument in arguments)
//                 start.ArgumentList.Add(argument);
//             return Process.Start(start) != null;
//         }
//         catch
//         {
//             return false;
//         }
//     }

//     private static string EscapePosix(string value) =>
//         "'" + value.Replace("'", "'\\''") + "'";

//     internal static string LoadPythonScript()
//     {
//         using Stream script = typeof(TerminalLauncher).Assembly.GetManifestResourceStream(ScriptResource)
//             ?? throw new InvalidOperationException($"Embedded terminal client '{ScriptResource}' is missing.");
//         using var reader = new StreamReader(script, Encoding.UTF8);
//         return reader.ReadToEnd();
//     }
// }
