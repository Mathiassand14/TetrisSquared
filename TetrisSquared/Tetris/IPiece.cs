using System.Drawing;
using TetrisSquared.UI;

namespace TetrisSquared.Tetris;



public interface IPiece
{
    IBlock?[,] Blocks { get; }
    RotatePoint RotatePoint => new RotatePoint(size: new Vector2u(Blocks.GetLength(0), Blocks.GetLength(1)));
    string Name => GetType().Name;
}
