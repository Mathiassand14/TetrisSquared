using System.Collections.Concurrent;
using TetrisSquared.Tetris;

namespace TetrisSquared.UI;

public interface IScreenManager
{
    void Init(Func<IReadOnlyList<Render>> getSnapshot, ConcurrentQueue<Action> actionQueue);

    Task UpdateAsync(IReadOnlyList<Render> boards, CancellationToken cancellationToken = default);

    Task StopAsync();
}
