using System.Drawing;
using DLL_Extensions.Blocks;
using TetrisSquared.Tetris;

namespace DLL_Extensions.Pieces;

public sealed class LTetromino : IPiece
{
    private static readonly IBlock Regular = new RegularBlock(Color.Orange, 'L');

    public string Name => "L";

    public IBlock?[,] Blocks { get; } = new IBlock?[,]
    {
        { null, Regular },
        { null, Regular },
        { Regular, Regular }
    };
}
