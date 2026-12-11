using System;

namespace TetrisSquared.Tetris;

public sealed partial class Board
{
    private IBlock?[,] CreatePlayfield()
    {
        var playfield = new IBlock?[Blocks.GetLength(0), Blocks.GetLength(1) + _spawnHeight];
        for (int x = 0; x < playfield.GetLength(0); x++)
            for (int y = 0; y < Blocks.GetLength(1); y++)
                playfield[x, y + _spawnHeight] = Blocks[x, y];

        // Blocks is padded to a square for rotation, so the spawn area must sit directly
        // above the shape's top edge; otherwise null padding rows separate it from the board.
        (Vector2u size, Vector2u origin) = GetCompactBounds(Blocks);
        for (int x = origin.X; x < origin.X + size.X; x++)
            for (int y = origin.Y; y < origin.Y + _spawnHeight; y++)
                playfield[x, y] = _oobBlock;

        return playfield;
    }

    private Board CreatePiece()
    {
        if (Level == 0)
            throw new InvalidOperationException("A level-zero board cannot contain another piece.");

        if (_posiblePieces.Length == 0)
            throw new InvalidOperationException("No pieces are available to generate.");

        IPiece piece = _posiblePieces[Random.Shared.Next(_posiblePieces.Length)];
        Board b =  new Board(_posiblePieces, piece, (ushort)(Level - 1),
            _emptyBlock, _oobBlock, (ushort)_nextPieces.Length,GravityStrength, _renders)
        {
            Parent = this
        };
        
        return b;
    }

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

        return level != 0
            ? (ResizeBoard(piece.Blocks,
                multiplier,
                emptyBlock,
                oobBlock), piece.Name, ResizeRotatePoint(piece.RotatePoint,
                multiplier))
            : (piece.Blocks, piece.Name, piece.RotatePoint);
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
