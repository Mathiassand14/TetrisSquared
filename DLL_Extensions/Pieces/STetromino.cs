using System.Drawing;
using DLL_Extensions.Blocks;
using TetrisSquared.Tetris;

namespace DLL_Extensions.Pieces;

public sealed class STetromino : IPiece
{
    private static readonly IBlock Regular = new RegularBlock(Color.Lime, 'S');

    public string Name => "S";

    public IBlock?[,] Blocks { get; } = new IBlock?[,]
    {
        { null, Regular },
        { Regular, Regular },
        { Regular, null }
    };
}
