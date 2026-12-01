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
            Input = terminal.Input;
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
            Input?.Close();
            Input = null;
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
        public StreamWriter Out { get; }
        public TextReader Input { get; }

        private TerminalGenerator(TcpListener listener, TcpClient client, NetworkStream networkStream)
        {
            _listener = listener;
            _client = client;
            _networkStream = networkStream;
            Out = new StreamWriter(
                networkStream,
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
                bufferSize: 1024,
                leaveOpen: true)
            {
                AutoFlush = true
            };
            Input = new TerminalInputReader(networkStream, () => IsAlive = false);
            Out.WriteLine("Terminal connected.");
            IsAlive = true;
        }

        private sealed class TerminalInputReader(
            NetworkStream networkStream,
            Action onDisconnect) : StreamReader(
                networkStream,
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
                detectEncodingFromByteOrderMarks: false,
                bufferSize: 1024,
                leaveOpen: true)
        {
            public override async ValueTask<int> ReadAsync(
                Memory<char> buffer,
                CancellationToken cancellationToken = default)
            {
                int charsRead = await base.ReadAsync(buffer, cancellationToken);
                if (charsRead == 0)
                    onDisconnect();
                return charsRead;
            }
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
            string pythonCode =
                "import codecs, os, socket, sys, threading\n" +
                $"s = socket.create_connection(('127.0.0.1', {port}))\n" +
                "decoder = codecs.getincrementaldecoder('utf-8')('replace')\n" +
                "def show(data):\n" +
                "    text = decoder.decode(data)\n" +
                "    if text:\n" +
                "        sys.stdout.write(text)\n" +
                "        sys.stdout.flush()\n" +
                "if os.name == 'nt':\n" +
                "    import msvcrt\n" +
                "    special = {'H': b'\\x1b[A', 'P': b'\\x1b[B', 'M': b'\\x1b[C', 'K': b'\\x1b[D', " +
                "'G': b'\\x1b[H', 'O': b'\\x1b[F', 'I': b'\\x1b[5~', 'Q': b'\\x1b[6~', " +
                "'R': b'\\x1b[2~', 'S': b'\\x1b[3~'}\n" +
                "    def send_keys():\n" +
                "        while True:\n" +
                "            key = msvcrt.getwch()\n" +
                "            if key in ('\\x00', '\\xe0'):\n" +
                "                data = special.get(msvcrt.getwch())\n" +
                "                if data is not None:\n" +
                "                    s.sendall(data)\n" +
                "            elif key == '\\r':\n" +
                "                s.sendall(b'\\n')\n" +
                "            else:\n" +
                "                s.sendall(key.encode('utf-8', errors='replace'))\n" +
                "    threading.Thread(target=send_keys, daemon=True).start()\n" +
                "    while True:\n" +
                "        chunk = s.recv(4096)\n" +
                "        if not chunk:\n" +
                "            break\n" +
                "        show(chunk)\n" +
                "else:\n" +
                "    import os, select, termios, tty\n" +
                "    fd = sys.stdin.fileno()\n" +
                "    old = termios.tcgetattr(fd)\n" +
                "    try:\n" +
                "        tty.setcbreak(fd)\n" +
                "        while True:\n" +
                "            readable, _, _ = select.select([s, fd], [], [])\n" +
                "            if fd in readable:\n" +
                "                data = os.read(fd, 4096)\n" +
                "                if not data:\n" +
                "                    break\n" +
                "                data = data.replace(b'\\r\\n', b'\\n').replace(b'\\r', b'\\n')\n" +
                "                s.sendall(data)\n" +
                "            if s in readable:\n" +
                "                chunk = s.recv(4096)\n" +
                "                if not chunk:\n" +
                "                    break\n" +
                "                show(chunk)\n" +
                "    finally:\n" +
                "        termios.tcsetattr(fd, termios.TCSADRAIN, old)";

            if (OperatingSystem.IsWindows())
            {
                string escapedPython = pythonCode.Replace("'", "''");
                string powershellCommand =
                    "$pythonScript = '" + escapedPython + "'; " +
                    "if (Get-Command py -ErrorAction SilentlyContinue) { " +
                    "py -3 -c $pythonScript } else { python -c $pythonScript }";
                ProcessStartInfo startInfo = new()
                {
                    FileName = "powershell.exe",
                    UseShellExecute = true
                };
                startInfo.ArgumentList.Add("-NoExit");
                startInfo.ArgumentList.Add("-Command");
                startInfo.ArgumentList.Add(powershellCommand);
                Process.Start(startInfo);
            }
            else if (OperatingSystem.IsLinux())
            {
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
            Input.Dispose();
            await Out.DisposeAsync();
            await _networkStream.DisposeAsync();
            _client.Dispose();
            _listener.Stop();
            IsAlive = false;
        }
    }
}