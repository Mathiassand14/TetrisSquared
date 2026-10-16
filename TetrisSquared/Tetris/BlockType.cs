namespace TetrisSquared.Tetris;

public enum BlockType
{
    Regular = 0,
    
    // Empty is for Blocks that are on the board but not filed with actual blocks
    Empty = 1,
    
    // OOB is Blocks that are required to get the pieces to Empty Blocks they are thus drawn but placing on them will result in ending that round.
    OOB = 2,
    
    // BOA is Blocks that are not drawn 
    BOA = 3,
}