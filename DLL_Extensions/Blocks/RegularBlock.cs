using System.Drawing;
using TetrisSquared.Tetris;
using TetrisSquared.UI;

namespace DLL_Extensions.Blocks;

public sealed class RegularBlock(Color color, char character) : IBlock
{
    public RegularBlock() : this(Color.Cyan, 'C'){}
    public BlockType Type => BlockType.Regular;
    public bool CanPixelMap => true;

    public string Name => "Regular";
    
    public int[,] AsPixelMap()
    {
        int[,] result = new int[1, 1];
        result[0, 0] = color.ToHex();
        return result;
    }

    public FormatedChar AsChar() => new FormatedChar
        {
            forgroundColor = color.ToRgb(),
            backgroundColor = color.ToRgb(),
            Character = character
        };

    public Tuple<int, int, IDrawable?>[] GetChildren() => [];
}
