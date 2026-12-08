using System.Drawing;
using DLL_Extensions.Blocks;
using TetrisSquared.Tetris;

namespace DLL_Extensions.Pieces;

public sealed class JTetromino : IPiece
{
    private static readonly IBlock Regular = new RegularBlock(Color.Blue, 'J');

    public string Name => "J";

    public IBlock?[,] Blocks { get; } = new IBlock?[,]
    {
        { Regular, Regular },
        { null, Regular },
        { null, Regular }
    };
}
