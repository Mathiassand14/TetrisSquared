using System.Runtime.CompilerServices;

namespace TetrisSquared.Tetris;



public interface IPiece
{
    IBlock?[,] Blocks { get; }
    string Name { get; }
    RotatePoint RotatePoint { get; }
    
}
