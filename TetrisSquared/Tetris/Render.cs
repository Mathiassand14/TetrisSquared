using CommunityToolkit.HighPerformance;

namespace TetrisSquared.Tetris;

public readonly struct Render(
    ReadOnlyMemory2D<IBlock?> blocks,
    ushort level,
    ReadOnlyMemory2D<IBlock?>? hold,
    ReadOnlyMemory2D<IBlock?>?[] nextPieces)
{
    public readonly ReadOnlyMemory2D<IBlock?> Blocks = blocks;
    public readonly ReadOnlyMemory2D<IBlock?>? Hold = hold;
    public readonly ReadOnlyMemory2D<IBlock?>?[] NextPieces = nextPieces;
    public readonly ushort Level = level;
}