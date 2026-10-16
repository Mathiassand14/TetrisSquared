using System.Net.Security;

namespace TetrisSquared.Tetris;

public sealed class Board : Tetramino, ITetramino
{
    private readonly IBlock _emptyBlock;
    private readonly IBlock _oobBlock;
    private Tetramino _piece;
    private  Tetramino[] _nextPieces;
    private Vector2u _piecePosition;
    private UInt16 _level;
    
    public Board(IBlock[,] blocks, RotatePoint rotatePoint, UInt16 level, IBlock emptyBlock, IBlock oobBlock) : 
        base(GetBoard(blocks, level, emptyBlock, oobBlock), GetRotatePoint(rotatePoint, level))
    {
        if (emptyBlock.Type != BlockType.Empty)
            throw new ArgumentException("Type of empty block is not empty");
            
        if (oobBlock.Type !=  BlockType.OOB)
            throw new ArgumentException("Type of oob block is not OOB");
            
        _emptyBlock = emptyBlock;
        
        _oobBlock = oobBlock;
        
    }

    public new IBlock[,] Blocks
    {
        get
        {
            
        }
    }

    private static RotatePoint GetRotatePoint(RotatePoint rotatePoint,UInt16 level)
    {
        return rotatePoint * (UInt16)Math.Pow(8, level);
    }
 
    private static IBlock[,] GetBoard(
        IBlock[,] blocks,
        UInt16 level,
        IBlock emptyBlock,
        IBlock oobBlock)
    {
        UInt16 multiplier = (UInt16)Math.Pow(8, level);
        if (multiplier == 0)
            return blocks;

        int rows = checked(blocks.GetLength(0) * multiplier);
        int cols = checked(blocks.GetLength(1) * multiplier);

        IBlock[,] board = new IBlock[rows, cols];

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                IBlock block = blocks[y / multiplier, x / multiplier];

                board[y, x] =
                    Equals(block, emptyBlock) || Equals(block, oobBlock)
                        ? oobBlock
                        : emptyBlock;
            }
        }

        return board;
    }
    


}
