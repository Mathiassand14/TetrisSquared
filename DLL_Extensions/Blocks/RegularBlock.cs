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
    
    public Color[,] AsPixelMap()
    {
        Color[,] result = new Color[1, 1];
        result[0, 0] = color;
        return result;
    }

    public FormatedChar AsChar() => new FormatedChar
        {
            forgroundColor = color,
            backgroundColor = color,
            Character = character
        };


}
