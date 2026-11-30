using TetrisSquared.UI;

namespace TetrisSquared.Tetris;



public interface IPiece : IDrawable
{
    IBlock?[,] Blocks { get; }
    string Name { get; }
    RotatePoint RotatePoint { get; }
}
