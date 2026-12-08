using System.Drawing;
using DLL_Extensions.Blocks;
using TetrisSquared.Tetris;

namespace DLL_Extensions.Pieces;

public sealed class OTetromino : IPiece
{
    private static readonly IBlock Regular = new RegularBlock(Color.Yellow, 'O');

    public string Name => "O";

    public IBlock?[,] Blocks { get; } = new IBlock?[,]
    {
        { Regular, Regular },
        { Regular, Regular }
    };
}
