namespace TetrisSquared.Pickers;
using TetrisSquared.Tetris;
using static TetrisSquared.Pickers.Handlers.Picker;

static class Piece
{
    private static readonly Type targetType = typeof(PieceX);
    private static Type[]? availableTypes;
    public static void Init(string? path = null, bool replaceTypes = false, bool appendTypes = false)
    {
        Update(targetType, ref availableTypes, replaceTypes, appendTypes, path);
    }
    public static Type Get(int index = -1)
    {
        return PickType(targetType, ref availableTypes, index);
    }
}