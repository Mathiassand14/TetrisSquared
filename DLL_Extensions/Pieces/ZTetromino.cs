using System.Drawing;
using DLL_Extensions.Blocks;
using TetrisSquared.Tetris;
using TetrisSquared.UI;

namespace DLL_Extensions.Pieces;

public sealed class ZTetromino : IPiece
{
    private static readonly IBlock Regular = new RegularBlock(Color.Red, 'Z');

    public string Name => "Z";

    public IBlock?[,] Blocks { get; } = new IBlock?[,]
    {
        { Regular, null },
        { Regular, Regular },
        { null, Regular }
    };
}
