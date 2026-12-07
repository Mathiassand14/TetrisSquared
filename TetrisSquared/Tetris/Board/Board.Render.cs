using CommunityToolkit.HighPerformance;

namespace TetrisSquared.Tetris;

public sealed partial class Board
{
    public Render[] GetRenders =>
    [ GetRender, .._piece?.GetRenders ?? []];

    private Render GetRender =>
        new(
            new ReadOnlyMemory2D<IBlock?>(CombinedPlayfield),
            Level,
            _heldPiece?.CompactBlocks,
            _nextPieces.Select(piece => piece?.CompactBlocks).ToArray(),
            Name,
            IsDone,
            !IsDone && _piece is { IsDone: true },
            HoldAvailable,
            ChunkSize,
            _piecePosition
        );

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
            if (_piece is not null)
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
            ReadOnlySpan2D<IBlock?> compacted = CompactBlocks.Span;
            ushort largestPiece = LargestPiece;

            Span2D<IBlock?> destination = new IBlock?[compacted.Height, compacted.Width + largestPiece];
            destination[..,..largestPiece].Fill(_oobBlock);
            compacted.CopyTo(destination[.., largestPiece..]);
            return destination.ToArray();
        }
    }

    private ushort LargestPiece =>
        (ushort)_posiblePieces.SelectMany(x => new[]
        {
            x.Blocks.GetLength(0),
            x.Blocks.GetLength(1)
        }).Max();

    private ReadOnlyMemory2D<IBlock?> CompactBlocks
    {
        get
        {
            IBlock?[,] combined = CombinedBlocks;
            (Vector2u size, Vector2u position) = GetCompactBounds(combined);

            if (size.X == 0 || size.Y == 0)
                return ReadOnlyMemory2D<IBlock?>.Empty;

            ReadOnlyMemory2D<IBlock?> blocks = combined;

            return blocks.Slice(
                position.X,
                position.Y,
                size.X,
                size.Y
            );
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
