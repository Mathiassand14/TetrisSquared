namespace TetrisSquared.Tetris;

public sealed partial class Board
{
    private static bool CanMoveTo(IBlock?[,] blocks, IBlock?[,] piece, Vector2i position)
        => Fits(blocks, piece, position, allowOob: true);

    private static bool Placeable(IBlock?[,] blocks, IBlock?[,] piece, Vector2i position)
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
}
