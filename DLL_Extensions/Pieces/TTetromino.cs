using System.Drawing;
using DLL_Extensions.Blocks;
using TetrisSquared.Tetris;

namespace DLL_Extensions.Pieces;

public sealed class TTetromino : IPiece
{
    private static readonly IBlock Regular = new RegularBlock(Color.Purple, 'T');

    public string Name => "T";

    public IBlock?[,] Blocks { get; } = new IBlock?[,]
    {
        { null, Regular },
        { Regular, Regular },
        { null, Regular }
    };
}
