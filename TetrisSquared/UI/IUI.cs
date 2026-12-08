using System.Collections.Concurrent;
using TetrisSquared.Tetris;

namespace TetrisSquared.UI;

public interface IUI
{
    string Name { get; }

    Task RunAsync(
        Func<Render> getRender,
        ConcurrentQueue<Action> actionQueue,
        CancellationToken cancellationToken);
}
