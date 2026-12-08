using System.Drawing;
using DLL_Extensions.Blocks;
using TetrisSquared.Tetris;

namespace DLL_Extensions.Pieces;

public sealed class ITetromino : IPiece
{
    private static readonly IBlock Regular = new RegularBlock(Color.Cyan, 'I');

    public string Name => "I";

    public IBlock?[,] Blocks { get; } = new IBlock?[,]
    {
        { Regular },
        { Regular },
        { Regular },
        { Regular }
    };
}
