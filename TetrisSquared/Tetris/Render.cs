using CommunityToolkit.HighPerformance;

namespace TetrisSquared.Tetris;

public readonly struct Render(
    IBlock?[,] blocks,
    ushort level,
    IBlock?[,]? hold,
    IBlock?[,]?[] nextPieces,
    string name = "",
    bool isDone = false,
    bool isActive = false,
    bool holdAvailable = true,
    ushort chunkSize = 1,
    Vector2i piecePosition = default)
{
    public readonly IBlock?[,] Blocks = blocks;
    public readonly IBlock?[,]? Hold = hold;
    public readonly IBlock?[,]?[] NextPieces = nextPieces;
    public readonly ushort Level = level;
    public readonly string Name = name;
    public readonly bool IsDone = isDone;
    public readonly bool IsActive = isActive;
    public readonly bool HoldAvailable = holdAvailable;
    public readonly ushort ChunkSize = chunkSize;
    public readonly Vector2i PiecePosition = piecePosition;
}
