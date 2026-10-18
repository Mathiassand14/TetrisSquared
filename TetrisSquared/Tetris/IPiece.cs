using System.Runtime.CompilerServices;
using TetrisSquared.controller;

namespace TetrisSquared.Tetris;



public interface IPiece
{
    IBlock?[,] Blocks { get; }
    string Name { get; }
    RotatePoint RotatePoint { get; }
    static virtual Options? Options => null;
}
