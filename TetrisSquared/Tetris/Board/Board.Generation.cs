using System;

namespace TetrisSquared.Tetris;

public sealed partial class Board
{
    private static (IBlock?[,] Blocks, string Name, RotatePoint RotatePoint) ResizePiece(
        IPiece piece,
        ushort level,
        IBlock emptyBlock,
        IBlock oobBlock)
    {
        ArgumentNullException.ThrowIfNull(piece.Blocks);
        ArgumentNullException.ThrowIfNull(emptyBlock);
        ArgumentNullException.ThrowIfNull(oobBlock);

        if (emptyBlock.Type != BlockType.Empty)
            throw new ArgumentException("Block type must be Empty.", nameof(emptyBlock));

        if (oobBlock.Type != BlockType.OOB)
            throw new ArgumentException("Block type must be OOB.", nameof(oobBlock));

        ushort multiplier = ResizeMultiplier(level);

        return (
            ResizeBoard(piece.Blocks, multiplier, emptyBlock, oobBlock),
            piece.Name,
            ResizeRotatePoint(piece.RotatePoint, multiplier));
    }

    private static ushort ResizeMultiplier(ushort level)
    {
        int multiplier = 1;

        for (ushort i = 0; i < level; i++)
            multiplier = checked(multiplier * 8);

        return checked((ushort)multiplier);
    }

    private static RotatePoint ResizeRotatePoint(
        RotatePoint rotationPoint,
        ushort multiplier)
    {
        
        float offset = (multiplier - 1) / 2f;

        return new RotatePoint(
            rotationPoint.X * multiplier + offset,
            rotationPoint.Y * multiplier + offset);
    }

    private static IBlock?[,] ResizeBoard(
        IBlock?[,] blocks,
        ushort multiplier,
        IBlock emptyBlock,
        IBlock oobBlock)
    {
        ushort width = checked((ushort)(blocks.GetLength(0) * multiplier));
        ushort height = checked((ushort)(blocks.GetLength(1) * multiplier));

        var board = new IBlock?[width, height];

        for (ushort x = 0; x < width; x++)
        {
            for (ushort y = 0; y < height; y++)
            {
                IBlock? block = blocks[x / multiplier, y / multiplier];

                board[x, y] = block?.Type switch
                {
                    null => null,
                    BlockType.Regular => emptyBlock,
                    BlockType.Empty or BlockType.OOB => oobBlock,
                    _ => throw new ArgumentException("Unknown block type.", nameof(blocks))
                };
            }
        }

        return board;
    }
}
