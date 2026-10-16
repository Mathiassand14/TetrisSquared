namespace TetrisSquared.Tetris;


public interface ITetramino
{
    Vector2u Size { get; }
    IBlock[,]  Blocks { get; }
    IBlock? this[int x, int y] { get; }
    IBlock? this[Vector2u position] { get; }
}
