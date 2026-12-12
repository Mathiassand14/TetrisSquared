using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using TetrisSquared.Tetris;
using TetrisSquared.UI;

namespace OpenMaui.GUI;

internal sealed class MauiWindow
{
    private readonly bool keyboard;
    private Process? process;
    private TcpClient? client;
    private StreamReader? input;
    private StreamWriter? output;
    private CancellationTokenSource? stop;
    private Task? inputWatcher;
    private volatile bool alive;
    private IBlock?[,]? lastBlocks;

    public MauiWindow(bool keyboard) => this.keyboard = keyboard;

    public bool Alive
    {
        get
        {
            if (inputWatcher is { IsFaulted: true })
                inputWatcher.GetAwaiter().GetResult();
            return alive && process is { HasExited: false };
        }
    }

    public bool Create(Actions actions, int width = -1, int height = -1)
    {
        ArgumentNullException.ThrowIfNull(actions);
        if (process is not null)
            throw new InvalidOperationException("This OpenMaui instance has already been created.");
        if (width == -1) width = 10;
        if (height == -1) height = 20;
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        string assemblyPath = typeof(MauiWindow).Assembly.Location;
        if (!File.Exists(Path.ChangeExtension(assemblyPath, ".runtimeconfig.json")))
            throw new FileNotFoundException("Copy the complete OpenMaui build output, including its runtimeconfig and dependencies.");

        TcpListener listener = new(IPAddress.Loopback, 0);
        using CancellationTokenSource startup = new(TimeSpan.FromSeconds(20));
        bool created = false;
        try
        {
            listener.Start();
            string token = Guid.NewGuid().ToString("N");
            ProcessStartInfo start = new("dotnet")
            {
                UseShellExecute = false,
                WorkingDirectory = Path.GetDirectoryName(assemblyPath)!
            };
            foreach (string argument in new[]
            {
                assemblyPath, "--tetris-port",
                ((IPEndPoint)listener.LocalEndpoint).Port.ToString(CultureInfo.InvariantCulture),
                "--tetris-token", token, "--width", width.ToString(CultureInfo.InvariantCulture),
                "--height", height.ToString(CultureInfo.InvariantCulture)
            })
                start.ArgumentList.Add(argument);
            if (keyboard)
                start.ArgumentList.Add("--keyboard");
            process = Process.Start(start) ?? throw new InvalidOperationException("Could not start OpenMaui.");

            Task<TcpClient> accept = listener.AcceptTcpClientAsync(startup.Token).AsTask();
            Task exited = process.WaitForExitAsync(startup.Token);
            if (Task.WhenAny(accept, exited).GetAwaiter().GetResult() == exited)
            {
                exited.GetAwaiter().GetResult();
                throw new InvalidOperationException($"OpenMaui exited before connecting (exit code {process.ExitCode}). See its error output.");
            }
            client = accept.GetAwaiter().GetResult();
            client.NoDelay = true;
            NetworkStream stream = client.GetStream();
            input = new StreamReader(stream, Encoding.UTF8, false, 4096, leaveOpen: true);
            output = new StreamWriter(stream, new UTF8Encoding(false), 4096, leaveOpen: true) { AutoFlush = true };
            string? ready = input.ReadLineAsync(startup.Token).AsTask().GetAwaiter().GetResult();
            if (ready != $"ready:{token}")
                throw new InvalidDataException("OpenMaui did not acknowledge that its UI dispatcher is ready.");
            startup.Cancel();

            stop = new CancellationTokenSource();
            alive = true;
            inputWatcher = WatchActionsAsync(input, actions, stop.Token);
            created = true;
            return true;
        }
        catch (OperationCanceledException ex) when (startup.IsCancellationRequested)
        {
            throw new TimeoutException("OpenMaui did not start its UI dispatcher within 20 seconds. See the child process's error output.", ex);
        }
        finally
        {
            listener.Stop();
            if (!created)
                Destroy();
        }
    }

    public bool Draw(Render render)
    {
        ArgumentNullException.ThrowIfNull(render);
        if (!Alive || output is null)
            return false;
        IBlock?[,] blocks = render.Blocks;
        if (ReferenceEquals(blocks, lastBlocks))
            return true;
        output.WriteLine(JsonSerializer.Serialize(BoardFrame.FromBlocks(blocks, render.Name, lastBlocks)));
        lastBlocks = blocks;
        return true;
    }

    public bool Destroy()
    {
        alive = false;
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
            try
            {
                // Closing the connection tells this instance's GUI to exit.
                output?.Dispose();
            }
            finally
            {
                client?.Dispose();
                input?.Dispose();
                stop?.Dispose();
                if (process is not null)
                {
                    try
                    {
                        if (!process.WaitForExit(5000))
                        {
                            process.Kill();
                            process.WaitForExit();
                        }
                    }
                    finally { process.Dispose(); }
                }
                process = null;
                client = null;
                input = null;
                output = null;
                stop = null;
                inputWatcher = null;
                lastBlocks = null;
            }
        }
        return true;
    }

    private async Task WatchActionsAsync(StreamReader reader, Actions actions, CancellationToken cancellationToken)
    {
        try
        {
            while (await reader.ReadLineAsync(cancellationToken) is { } line)
                GuiActionDispatcher.Trigger(JsonSerializer.Deserialize<GuiAction>(line), actions);
        }
        finally { alive = false; }
    }
}
