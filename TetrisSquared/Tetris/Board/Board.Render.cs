using CommunityToolkit.HighPerformance;

namespace TetrisSquared.Tetris;

public sealed partial class Board
{
    private Render[] GetRenders =>
    [ GetRender, .._piece?.GetRenders ?? []];
        
    private Render GetRender
    {
        get =>
            new(
                new ReadOnlyMemory2D<IBlock?>(Blocks),
                Level,
                _heldPiece?.CompactBlocks,
                _nextPieces.Select(piece => piece?.CompactBlocks).ToArray()
            );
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
            (Vector2u size, Vector2u position) = Compact;

            if (size.X == 0 || size.Y == 0)
                return ReadOnlyMemory2D<IBlock?>.Empty;

            ReadOnlyMemory2D<IBlock?> blocks = _blocks[Rotation.Deg0];

            return blocks.Slice(
                position.X,
                position.Y,
                size.X,
                size.Y
            );
        }
    }

    private (Vector2u Size, Vector2u Position) Compact
    {
        get
        {
            IBlock?[,] blocks = _blocks[Rotation.Deg0];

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

