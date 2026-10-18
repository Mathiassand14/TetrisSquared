using CommunityToolkit.HighPerformance;

namespace TetrisSquared.Tetris;

public readonly struct Render
{
    public readonly ReadOnlyMemory2D<IBlock?> Blocks;
    public readonly ReadOnlyMemory2D<IBlock?>? Hold;
    public readonly ReadOnlyMemory2D<IBlock?>?[] NextPieces;
    public readonly ushort Level;

    public Render(
        ReadOnlyMemory2D<IBlock?> blocks,
        ushort level,
        ReadOnlyMemory2D<IBlock?>? hold,
        ReadOnlyMemory2D<IBlock?>?[] nextPieces)
    {
        Blocks = blocks;
        Level = level;
        Hold = hold;
        NextPieces = nextPieces;
    }
}