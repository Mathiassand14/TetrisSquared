namespace TetrisSquared.Tetris;



public abstract class PieceX : Tetramino
{
    protected PieceX(IBlock[,] shape, RotatePoint rotationPoint)
        : base(shape, rotationPoint)
    {
    }


}
