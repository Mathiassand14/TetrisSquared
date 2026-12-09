namespace TetrisSquared.Tetris;

public sealed partial class Board
{
    public void Left() => Left(false);

    public void Right() => Right(false);

    public void Down() => Down(false);

    public void Left(bool fineMovement) => HandleAction(board => board.TryMove(new Vector2i(-1, 0),fineMovement: fineMovement));

    public void Right(bool fineMovement) => HandleAction(board => board.TryMove(new Vector2i(1, 0), fineMovement: fineMovement));

    public void Down(bool fineMovement) => HandleAction(board => board.TryMove(new Vector2i(0, 1), fineMovement: fineMovement));

    public void RotateRight() => HandleAction(board => board.TryRotate(RotationDirection.Clockwise));

    public void RotateLeft() => HandleAction(board => board.TryRotate(RotationDirection.CounterClockwise));

    public void Drop() => HandleAction(board => board.DropPiece());

    public void PlaceHere() => HandleAction(board => board.TryPlacePiece());

    public void Hold() => HandleAction(board => board.HoldPiece());

    private void HandleAction(Action<Board> action)
    {
        if (IsDone)
            return;

        Board piece = Piece;
        if (piece.IsDone)
            action(this);
        else
            piece.HandleAction(action);
    }
}
