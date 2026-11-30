using TetrisSquared.Tetris;
using Pickers = TetrisSquared.Pickers;
using IBlock = TetrisSquared.Tetris.IBlock;
using IPiece = TetrisSquared.Tetris.IPiece;
using UIX = TetrisSquared.UI.UIX;
using IDrawable = TetrisSquared.UI.IDrawable;
using FormatedChar = TetrisSquared.UI.FormatedChar;
using Actions = TetrisSquared.UI.Actions;
using System.Net.Sockets;
using System.Text;
using System.Net;
using System.Diagnostics;
namespace DLL_Extensions.Default
{
    public class Block_example : IBlock
    {
        public Block_example()
        {
            byte[][] colors = FormatedChar.GetRandomStrongColors();
            Character = (char)Random.Shared.Next('A', 'Z' + 1);
            forgroundColor = colors[0];
            backgroundColor = colors[1];
        }
        BlockType IBlock.Type => BlockType.Regular;
        string IBlock.Name => "Block_example";
        bool IDrawable.IsRecursive => false;
        bool IDrawable.CanPixelMap => false;
        private readonly char Character;
        private readonly byte[] forgroundColor;
        private readonly byte[] backgroundColor;
        FormatedChar IDrawable.AsChar()
        {
            return new FormatedChar(Character, forgroundColor, backgroundColor);
        }

        int[][] IDrawable.AsPixelMap()
        {
            throw new NotImplementedException();
        }

        public Tuple<int, int, IDrawable>[] GetChildren()
        {
            throw new NotImplementedException();
        }

    }
    public class Piece_example : IPiece
    {
        public IBlock? usedBlock;
        private readonly IBlock?[,] Blocks;
        IBlock?[,] IPiece.Blocks => Blocks;
        string IPiece.Name => "Piece_example";
        RotatePoint IPiece.RotatePoint => new(0, 0);

        bool IDrawable.IsRecursive => throw new NotImplementedException();

        bool IDrawable.CanPixelMap => throw new NotImplementedException();
        public Piece_example()
        {
            while (usedBlock == null || usedBlock.Type != BlockType.Regular){
                usedBlock = Pickers.Block.GetItemInstance();
            }
            Blocks = new IBlock?[,] {
                {usedBlock, null},
                {usedBlock, null},
                {usedBlock,usedBlock}
            };
        }
        Tuple<int, int, IDrawable>[] IDrawable.GetChildren()
        {
            // Create an array of tuples representing the children of this drawable.
            Tuple<int, int, IDrawable>[] ret =
            [
                new(0, 0, ((IPiece)this).Blocks[0,0] ?? throw new InvalidOperationException("Block is null.")),
                new(1, 0, ((IPiece)this).Blocks[1,0] ?? throw new InvalidOperationException("Block is null.")),
                new(2, 0, ((IPiece)this).Blocks[2,0] ?? throw new InvalidOperationException("Block is null.")),
                new(2, 1, ((IPiece)this).Blocks[2,1] ?? throw new InvalidOperationException("Block is null."))
            ];
            return ret;
        }
        int[][] IDrawable.AsPixelMap() => throw new NotImplementedException();
        FormatedChar IDrawable.AsChar() => throw new NotImplementedException();
    }
    public class UI_example : UIX
    {
        private TerminalGenerator? terminal;
        public UI_example()
        {
            Actions = new Actions();
            CanUsePixelMap = false;
            name = "TUI_example";
        }
        public override bool Alive()
        {
            if (terminal == null) return false;
            return terminal.IsAlive;
        }

        public override bool Clear()
        {
            if (terminal == null) return false;
            terminal.Out.WriteLine("\x1b[2J\x1b[H");
            return true;
        }

        public override bool Clear(int x, int y)
        {
            if (terminal == null) return false;
            terminal.Out.WriteLine($"\x1b[{y + 1};{x + 1}H\x1b[2J");
            return true;
        }

        public override bool Create()
        {
            if (terminal != null) return true;
            Task<TerminalGenerator> terminalTask = TerminalGenerator.OpenAsync();
            Debug.WriteLine("Waiting for terminal to open...");
            terminal = terminalTask.GetAwaiter().GetResult();
            Debug.WriteLine("Terminal opened.");
            if (terminal == null || !terminal.IsAlive)
            {
                return false;
            }
            return terminal.IsAlive;
        }

        public override bool Destroy()
        {
            if (terminal == null) return false;
            terminal.DisposeAsync().AsTask().Wait();
            if (terminal.IsAlive)
            {
                return false;
            }
            terminal = null;
            return true;
        }

        public override bool Draw(FormatedChar fc, int x, int y)
        {
            if (terminal == null) return false;
            terminal.Out.Write($"\x1b[{y + 1};{x + 1}H{FormatedChar.AnsiFormatted(fc)}");
            return true;
        }

        public override bool Draw(int[][] bitmap, int x, int y)
        {
            throw new NotImplementedException();
        }
    }
    class TerminalGenerator : IAsyncDisposable
    {
        private readonly TcpListener _listener;
        private readonly TcpClient _client;
        private readonly NetworkStream _networkStream;
        public bool IsAlive { get; private set; } = false;
        public CancellationTokenSource monitorCts { get; }
        public Task monitorTask { get; }
        public StreamWriter Out { get; }

        private TerminalGenerator(TcpListener listener, TcpClient client, NetworkStream networkStream)
        {
            _listener = listener;
            _client = client;
            _networkStream = networkStream;
            Out = new StreamWriter(networkStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
            {
                AutoFlush = true
            };
            Out.WriteLine("Terminal connected.");
            IsAlive = true;
            monitorCts = new CancellationTokenSource();
            monitorTask = MonitorDisconnectAsync(monitorCts.Token);
        }
        public static async Task<TerminalGenerator> OpenAsync(CancellationToken cancellationToken = default)
        {
            TcpListener listener = new(IPAddress.Loopback, 0);
            listener.Start();
            int port = ((IPEndPoint)listener.LocalEndpoint).Port;

            LaunchTerminalReader(port);

            using CancellationTokenSource timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(15));

            TcpClient client = await listener.AcceptTcpClientAsync(timeoutCts.Token);
            client.NoDelay = true;
            NetworkStream stream = client.GetStream();

            return new TerminalGenerator(listener, client, stream);
        }
        private static void LaunchTerminalReader(int port)
        {
            if (OperatingSystem.IsWindows())
            {
                string psScript =
                    $"$c = New-Object System.Net.Sockets.TcpClient('127.0.0.1', {port}); " +
                    "$s = $c.GetStream(); " +
                    "$r = [System.IO.StreamReader]::new($s, [System.Text.Encoding]::UTF8); " +
                    "$buffer = [char[]]::new(4096); " +
                    "while (($n = $r.Read($buffer, 0, $buffer.Length)) -gt 0) { " +
                    "[Console]::Out.Write($buffer, 0, $n); [Console]::Out.Flush() }";

                Process.Start(new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoExit -Command \"{psScript}\"",
                    UseShellExecute = true
                });
            }
            else if (OperatingSystem.IsLinux())
            {
                string pythonCode =
                    $"import socket, sys\ns = socket.create_connection(('127.0.0.1', {port}))\n" +
                    "while True:\n" +
                    "    chunk = s.recv(4096)\n" +
                    "    if not chunk:\n" +
                    "        break\n" +
                    "    sys.stdout.buffer.write(chunk)\n" +
                    "    sys.stdout.buffer.flush()";
                string bashScript = $"python3 -c {EscapePosix(pythonCode)}";

                (string FileName, string[] Arguments)[] candidates =
                [
                    ("x-terminal-emulator", ["-e", "bash", "-c", bashScript]),
                    ("gnome-terminal", ["--", "bash", "-c", bashScript]),
                    ("konsole", ["-e", "bash", "-c", bashScript]),
                    ("xfce4-terminal", ["-e", "bash", "-c", bashScript]),
                    ("xterm", ["-e", "bash", "-c", bashScript])
                ];

                foreach ((string fileName, string[] arguments) in candidates)
                {
                    if (TryStart(fileName, arguments))
                    {
                        return;
                    }
                }

                throw new PlatformNotSupportedException("No supported Linux terminal emulator found.");
            }
            else
            {
                throw new PlatformNotSupportedException("Only Windows and Linux are supported.");
            }
        }
        private static bool TryStart(string fileName, IEnumerable<string> arguments)
        {
            try
            {
                ProcessStartInfo startInfo = new()
                {
                    FileName = fileName,
                    UseShellExecute = false
                };
                foreach (string argument in arguments)
                {
                    startInfo.ArgumentList.Add(argument);
                }
                return Process.Start(startInfo) != null;
            }
            catch
            {
                return false;
            }
        }

        private static string EscapePosix(string value) =>
            "'" + value.Replace("'", "'\\''") + "'";

        public async ValueTask DisposeAsync()
        {
            try{
                monitorCts.Cancel();
            }catch{
                Debug.WriteLine("Client already closed.");
            }

            try{
                await monitorTask;
            }catch (OperationCanceledException){
                // Normal shutdown
            }catch{
                Debug.WriteLine("Monitor task already ended.");
            }

            try{
                monitorTask.Dispose();
            }catch{
                Debug.WriteLine("Monitor task already disposed or ended.");
            }

            _client.Close();
            _client.Dispose();
            _listener.Stop();
            await _networkStream.DisposeAsync();
            await Out.DisposeAsync();
            IsAlive = false;
        }
        private async Task MonitorDisconnectAsync(CancellationToken token)
        {
            byte[] buffer = new byte[1];
            try
            {
                while (!token.IsCancellationRequested)
                {
                    // Since C# only writes to this stream, a 0-byte read means the terminal closed
                    int bytesRead = await _networkStream.ReadAsync(buffer, token);
                    if (bytesRead == 0)
                    {
                        IsAlive = false;
                        break;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Normal shutdown
            }
            catch
            {
                IsAlive = false;
            }
        }
    }
}