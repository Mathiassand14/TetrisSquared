namespace TetrisSquared.Tetris;

public sealed partial class Board
{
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
