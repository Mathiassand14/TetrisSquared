namespace TetrisSquared.Tetris;

public sealed partial class Board
{
    private void ClearLines()
    {
        if (Parent is not null)
            return;

        int[] fullRows = (
            from y in Enumerable.Range(0, Blocks.GetLength(1))
            where IsFull(y)
            select y).ToArray();

        foreach (int y in fullRows)
            ClearRow(y);
    }

    private bool IsFull(int row) =>
        Enumerable.Range(0, Blocks.GetLength(0))
            .All(x => Blocks[x, row] is null or { Type: BlockType.Regular });

    private void ClearRow(int row)
    {
        int[] cells = (
            from x in Enumerable.Range(0, Blocks.GetLength(0))
            where Blocks[x, row] is not null
            select x).ToArray();

        foreach (int[] chunk in cells.Chunk(ResizeMultiplier(Level)))
        {
            foreach (int x in chunk)
                SetBlock(x, row, _emptyBlock);

            for (int y = row - 1; y >= 0; y--)
                if (chunk.All(x => Blocks[x, y] is not null && Blocks[x, y + 1] is { Type: BlockType.Empty }))
                    foreach (int x in chunk)
                    {
                        SetBlock(x, y + 1, Blocks[x, y]!);
                        SetBlock(x, y, _emptyBlock);
                    }
        }
    }

    private void SetBlock(int x, int y, IBlock block)
    {
        Blocks[x, y] = block;
        _playfield[x, y + _spawnHeight] = block;
    }
}
