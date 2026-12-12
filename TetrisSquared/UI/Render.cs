using TetrisSquared.Tetris;

namespace TetrisSquared.UI;

public sealed class Render(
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
    public Render() : this(new IBlock?[0, 0], 0, null, []) { }

    public IBlock?[,] Blocks { get; internal set; } = blocks;
    public IBlock?[,]? Hold { get; internal set; } = hold;
    public IBlock?[,]?[] NextPieces { get; internal set; } = nextPieces;
    public ushort Level { get; internal set; } = level;
    public string Name { get; internal set; } = name;
    public bool IsDone { get; internal set; } = isDone;
    public bool IsActive { get; internal set; } = isActive;
    public bool HoldAvailable { get; internal set; } = holdAvailable;
    public ushort ChunkSize { get; internal set; } = chunkSize;
    public Vector2i PiecePosition { get; internal set; } = piecePosition;
}
