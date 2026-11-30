using TetrisSquared.UI;
namespace TetrisSquared.Tetris;

public interface IBlock : IDrawable
{
    BlockType Type { get; }
    string Name { get; }
}
