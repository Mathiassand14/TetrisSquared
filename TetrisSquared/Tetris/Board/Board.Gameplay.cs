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

    private Vector2i GetSpawnPosition(Board piece)
    {
        (Vector2u boardSize, Vector2u boardOrigin) = GetCompactBounds(_playfield);
        (Vector2u pieceSize, Vector2u pieceOrigin) = GetCompactBounds(piece.Blocks);
        return new Vector2i(
            boardOrigin.X + (boardSize.X - pieceSize.X) / 2 - pieceOrigin.X,
            boardOrigin.Y - pieceOrigin.Y);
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

    private IEnumerable<Vector2i> RotationOffsets()
    {
        yield return new Vector2i(0, 0);
        for (int attempt = 0; attempt < ChunkSize; attempt++)
        {
            int distance = attempt == 0 ? ChunkSize : attempt;
            foreach (Vector2i offset in SquareRingOffsets(distance))
                yield return offset;
        }
    }

    private static IEnumerable<Vector2i> SquareRingOffsets(int distance)
    {
        yield return new Vector2i(0, distance);
        yield return new Vector2i(0, -distance);
        yield return new Vector2i(distance, 0);
        yield return new Vector2i(-distance, 0);

        for (int offset = -distance; offset < distance; offset++)
        {
            if (offset == 0) continue;
            yield return new Vector2i(offset, distance);
            yield return new Vector2i(-offset, -distance);
            yield return new Vector2i(distance, -offset);
            yield return new Vector2i(-distance, offset);
        }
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

    public bool CanMoveTo(IBlock?[,] blocks, IBlock?[,] piece, Vector2i position)
        => Fits(blocks, piece, position, allowOob: true);

    public bool Placeable(IBlock?[,] blocks, IBlock?[,] piece, Vector2i position)
        => Fits(blocks, piece, position, allowOob: false);

    private static bool Fits(IBlock?[,] blocks, IBlock?[,] piece, Vector2i position, bool allowOob)
    {
        for (int x = 0; x < piece.GetLength(0); x++)
        {
            for (int y = 0; y < piece.GetLength(1); y++)
            {
                if (piece[x, y] is null)
                    continue;

                int boardX = position.X + x;
                int boardY = position.Y + y;

                if (boardX < 0 || boardX >= blocks.GetLength(0) ||
                    boardY < 0 || boardY >= blocks.GetLength(1))
                    return false;

                BlockType? type = blocks[boardX, boardY]?.Type;
                if (type != BlockType.Empty && !(allowOob && type == BlockType.OOB))
                    return false;
            }
        }

        return true;
    }

    public void Update(bool paused = false)
    {
        double elapsedTime = _timer.Elapsed.TotalSeconds;
        _timer.Restart();
        if (paused)
            return;
        Gravity(elapsedTime);
    }

    private double _gravityProgress = 0;
    
    private void Gravity(double elapsedTime)
    {
        if (IsDone)
            return;

        Board piece = Piece;
        if (piece.IsDone)
        { 
            _gravityProgress += GravityStrength * elapsedTime * ChunkSize;
            ushort blocksToMove = (ushort)_gravityProgress;
            _gravityProgress %= 1;
            if (blocksToMove == 0 || TryMove(new Vector2i(0, 1), blocksToMove, true)) 
                return;
            TryPlacePiece();
            _gravityProgress = 0;
        }
        else piece.Gravity(elapsedTime);
    }

}
