using System.Collections.Concurrent;
using DLL_Extensions.UI;
using TetrisSquared.Tetris;
using TetrisSquared.UI;

namespace DLL_Extensions.ScreenManagers;

public sealed class ScreenManager : IScreenManager
{
    private readonly object lifecycleLock = new();
    private readonly Func<IUI> createUi;
    private CancellationTokenSource? cancellation;
    private Task[] runs = [];
    private Task? stopping;

    public ScreenManager() : this(() => new UI_example()) { }
    internal ScreenManager(Func<IUI> createUi) => this.createUi = createUi;

    public void Init(Func<IReadOnlyList<Render>> getSnapshot, ConcurrentQueue<Action> actionQueue)
    {
        lock (lifecycleLock)
        {
            if (cancellation is not null || stopping is { IsCompleted: false })
                throw new InvalidOperationException("Stop the current screens before initializing again.");
            Render[] initial = getSnapshot().ToArray();
            cancellation = new CancellationTokenSource();
            stopping = null;
            CancellationToken token = cancellation.Token;
            runs = initial.Select(frame => Task.Run(() => UntilStoppedAsync(
                () => createUi().RunAsync(BindRender(getSnapshot, frame), actionQueue, token), token))).ToArray();
        }
    }

    public Task UpdateAsync(IReadOnlyList<Render> boards, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    public Task StopAsync()
    {
        lock (lifecycleLock)
        {
            if (cancellation is null) return stopping ?? Task.CompletedTask;
            CancellationTokenSource source = cancellation;
            Task[] tasks = runs;
            return stopping ??= Task.Run(() => StopCoreAsync(source, tasks));
        }
    }

    private static Func<Render> BindRender(Func<IReadOnlyList<Render>> getSnapshot, Render initial)
    {
        var frameLock = new object();
        Render latest = initial;
        return () =>
        {
            lock (frameLock)
            {
                foreach (Render frame in getSnapshot())
                {
                    if (frame.Level != initial.Level) continue;
                    latest = frame;
                    break;
                }
                return latest;
            }
        };
    }

    private static async Task UntilStoppedAsync(Func<Task> run, CancellationToken token)
    {
        try { await run().ConfigureAwait(false); }
        catch (OperationCanceledException error) when (token.IsCancellationRequested && error.CancellationToken == token) { }
    }

    private async Task StopCoreAsync(CancellationTokenSource source, Task[] tasks)
    {
        Task cancel = source.CancelAsync();
        try { await Task.WhenAll(tasks.Append(cancel)).ConfigureAwait(false); }
        finally
        {
            lock (lifecycleLock)
            {
                runs = [];
                source.Dispose();
                cancellation = null;
            }
        }
    }
}
