using CommunityToolkit.HighPerformance;

namespace TetrisSquared.Tetris;

public readonly struct Render(
    ReadOnlyMemory2D<IBlock?> blocks,
    ushort level,
    ReadOnlyMemory2D<IBlock?>? hold,
    ReadOnlyMemory2D<IBlock?>?[] nextPieces,
    string name = "",
    bool isDone = false,
    bool isActive = false,
    bool holdAvailable = true,
    ushort chunkSize = 1,
    Vector2i piecePosition = default)
{
    public readonly ReadOnlyMemory2D<IBlock?> Blocks = blocks;
    public readonly ReadOnlyMemory2D<IBlock?>? Hold = hold;
    public readonly ReadOnlyMemory2D<IBlock?>?[] NextPieces = nextPieces;
    public readonly ushort Level = level;
    public readonly string Name = name;
    public readonly bool IsDone = isDone;
    public readonly bool IsActive = isActive;
    public readonly bool HoldAvailable = holdAvailable;
    public readonly ushort ChunkSize = chunkSize;
    public readonly Vector2i PiecePosition = piecePosition;
}
