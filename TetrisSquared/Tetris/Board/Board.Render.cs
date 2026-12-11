namespace TetrisSquared.Tetris;

public sealed partial class Board
{
    private Render _render = new();
    private static Render?[]? _renders;

    private void ClearChildRenders()
    {
        if (_renders is { } renders)
            Array.Clear(renders, 0, Level);
    }

    private void RefreshRenderChain()
    {
        if (_renders is null)
            return;
        UpdateRender();
        Parent?.RefreshRenderChain();
    }

    private Render UpdateRender()
    {
        _render.Blocks = Level != 0 ? GetCompactBoard : CompactBlocks;
        _render.Level = Level;
        _render.Hold = _heldPiece?.CompactBlocks;
        _render.NextPieces = [.. _nextPieces.Select(piece => piece?.CompactBlocks)];
        _render.Name = Name;
        _render.IsDone = IsDone;
        _render.IsActive = !IsDone && _piece is { IsDone: true };
        _render.HoldAvailable = HoldAvailable;
        _render.ChunkSize = ChunkSize;
        _render.PiecePosition = _piecePosition;
        if (Parent is null && _render.IsDone) _action?.TriggerQuit();
        return _render;
    }

    private IBlock?[,] CombinedBlocks
    {
        get
        {
            IBlock?[,] combined = (IBlock?[,])Blocks.Clone();
            if (_piece is null || IsDone)
                return combined;

            OverlayPiece(combined, _piece.CombinedBlocks,
                new Vector2i(_piecePosition.X, _piecePosition.Y - _spawnHeight));
            return combined;
        }
    }

    private IBlock?[,] CombinedPlayfield
    {
        get
        {
            IBlock?[,] combined = (IBlock?[,])_playfield.Clone();
            if (_piece is not null && !IsDone)
                OverlayPiece(combined, _piece.CombinedBlocks, _piecePosition);
            return combined;
        }
    }

    private static void OverlayPiece(IBlock?[,] board, IBlock?[,] piece, Vector2i position)
    {
        for (int x = 0; x < piece.GetLength(0); x++)
        {
            for (int y = 0; y < piece.GetLength(1); y++)
            {
                int boardX = position.X + x;
                int boardY = position.Y + y;
                if (boardX < 0 || boardX >= board.GetLength(0) ||
                    boardY < 0 || boardY >= board.GetLength(1))
                    continue;

                if (piece[x, y] is { } block)
                    board[boardX, boardY] = block;
            }
        }
    }

    private IBlock?[,] GetCompactBoard
    {
        get
        {
            IBlock?[,] blocks = Blocks;
            (Vector2u size, Vector2u position) = GetCompactBounds(blocks);
            int width = size.X;
            int height = size.Y;
            int padding = LargestPiece;
            var destination = new IBlock?[width, height + padding];
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height + padding; y++)
                    destination[x, y] = y < padding ? _oobBlock : blocks[position.X + x, position.Y + y - padding];

            if (_piece is not null && !IsDone)
                OverlayPiece(destination, _piece.CombinedBlocks,
                    new Vector2i(_piecePosition.X - position.X,
                        _piecePosition.Y - _spawnHeight - position.Y + padding));

            return destination;
        }
    }

    private ushort LargestPiece =>
        (ushort)_posiblePieces.SelectMany(x => new[]
        {
            x.Blocks.GetLength(0),
            x.Blocks.GetLength(1)
        }).Max();

    private IBlock?[,] CompactBlocks
    {
        get
        {
            IBlock?[,] combined = CombinedBlocks;
            (Vector2u size, Vector2u position) = GetCompactBounds(combined);

            var compacted = new IBlock?[size.X, size.Y];
            for (int x = 0; x < size.X; x++)
                for (int y = 0; y < size.Y; y++)
                    compacted[x, y] = combined[position.X + x, position.Y + y];
            return compacted;
        }
    }

    private (Vector2u Size, Vector2u Position) GetCompactBounds(IBlock?[,] blocks)
    {
        int[] xIndices = Enumerable.Range(0, blocks.GetLength(0))
            .Where(x => HasBlocks(blocks, x, Axis.X))
            .ToArray();

        int[] yIndices = Enumerable.Range(0, blocks.GetLength(1))
            .Where(y => HasBlocks(blocks, y, Axis.Y))
            .ToArray();

        if (xIndices.Length == 0 || yIndices.Length == 0)
            return (new(0, 0), new(0, 0));

        return (
            new(
                xIndices[^1] - xIndices[0] + 1,
                yIndices[^1] - yIndices[0] + 1
            ),
            new(xIndices[0], yIndices[0])
        );
    }

    private bool HasBlocks(IBlock?[,] blocks, int index, Axis axis)
    {
        return Enumerable.Range(0, blocks.GetLength((int)axis))
            .Any(i =>
            {
                var block = blocks[
                    axis == Axis.X ? index : i,
                    axis == Axis.Y ? index : i
                ];

                return block is not null &&
                       (Level != 0 || block.Type != BlockType.Empty);
            });

    }
}



internal enum Axis
{
    X = 1,
    Y = 0
}
