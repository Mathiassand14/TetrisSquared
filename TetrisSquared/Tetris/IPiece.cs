namespace TetrisSquared.Tetris;


public interface IPiece
{
    string Name { get; }
    RotatePoint RotationPoint { get; }
    IBlock[,] Shape { get; }
}
