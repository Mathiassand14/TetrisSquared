using TetrisSquared.UI;
namespace TetrisSquared.Tetris;

public interface IBlock : IDrawable
{
    BlockType Type { get; }
    string Name { get; }
    
    bool IDrawable.IsRecursive => false;
    bool IDrawable.CanPixelMap => true;
}
