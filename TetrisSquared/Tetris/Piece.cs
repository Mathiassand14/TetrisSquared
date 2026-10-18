namespace TetrisSquared.Tetris;



public readonly record struct Piece(IBlock?[,] Blocks, string Name, RotatePoint RotatePoint);
