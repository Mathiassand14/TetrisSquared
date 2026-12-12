namespace TetrisSquared.Tetris;

public sealed partial class Board
{
    private void DropPiece()
    {
        while (TryMove(new Vector2i(0, 1)))
        {
        }

        TryPlacePiece();
    }

    private void HoldPiece()
    {
        if (!_holdAvailable)
            return;

        Board current = Piece;
        _piece = _heldPiece ?? CreatePiece();
        _heldPiece = current;
        _piece.Rotation = Rotation.Deg0;
        _piecePosition = GetSpawnPosition(_piece);
        _holdAvailable = false;
        RefreshRenderChain();
    }

    private void GameOver()
    {
        IBlock?[,] current = Blocks;
        bool hasRegularBlocks = false;
        for (int x = 0; x < current.GetLength(0); x++)
            for (int y = 0; y < current.GetLength(1); y++)
                if (current[x, y]?.Type == BlockType.Regular)
                    hasRegularBlocks = true;
                else
                    current[x, y] = null;

        for (int step = 1; step < 4; step++)
        {
            current = RotateBlocks90(current);
            _blocks[(Rotation)(((int)Rotation + step) % 4)] = current;
        }

        IsDone = true;
        if (!hasRegularBlocks && Parent is { } parent && ReferenceEquals(parent._piece, this))
            parent._piece = null;
        RefreshRenderChain();
    }

    private bool TryMove(Vector2i offset, ushort moveCount = 1, bool fineMovement = false)
    {
        Board piece = Piece;
        int distance = fineMovement ? moveCount : ChunkSize * moveCount;
        Vector2i start = _piecePosition;
        for (int step = 0; step < distance; step++)
        {
            Vector2i next = _piecePosition + offset;
            if (!CanMoveTo(_playfield, piece.Blocks, next))
                break;

            _piecePosition = next;
        }

        if (_piecePosition == start)
            return false;
        RefreshRenderChain();
        return true;
    }

    private bool TryRotate(RotationDirection direction)
    {
        Board piece = Piece;
        Rotation next = (Rotation)(((int)piece.Rotation + (int)direction + 4) % 4);
        foreach (Vector2i offset in RotationOffsets())
        {
            Vector2i position = _piecePosition + offset;
            if (!CanMoveTo(_playfield, piece._blocks[next], position))
                continue;

            piece.Rotation = next;
            _piecePosition = position;
            RefreshRenderChain();
            return true;
        }

        return false;
    }

    private bool TryPlacePiece()
    {
        IBlock?[,] piece = Piece.Blocks;
        if (!CanMoveTo(_playfield, piece, _piecePosition))
            return false;

        if (!Placeable(_playfield, piece, _piecePosition))
        {
            GameOver();
            return false;
        }

        CopyPiece(piece);
        _piece = null;
        ClearLines();
        RefreshRenderChain();
        return true;
    }

    private void CopyPiece(IBlock?[,] piece)
    {
        for (int x = 0; x < piece.GetLength(0); x++)
        {
            for (int y = 0; y < piece.GetLength(1); y++)
            {
                if (piece[x, y] is { } block)
                {
                    _playfield[_piecePosition.X + x, _piecePosition.Y + y] = block;
                    Blocks[_piecePosition.X + x, _piecePosition.Y + y - _spawnHeight] = block;
                }
            }
        }
    }
}
