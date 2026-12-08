using TetrisSquared.UI;
namespace TetrisSquared.Tetris;

public interface IBlock : IDrawable
{
    BlockType Type { get; }
    int[,] IDrawable.AsPixelMap()
    {
        throw new NotImplementedException();
    }
}
