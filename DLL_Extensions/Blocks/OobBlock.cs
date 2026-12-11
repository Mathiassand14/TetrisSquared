using System.Drawing;
using TetrisSquared.Tetris;
using TetrisSquared.UI;

namespace DLL_Extensions.Blocks;

public sealed class OobBlock : IBlock
{
    public BlockType Type => BlockType.OOB;

    public string Name => "OOB";

    private Color color =  Color.FromArgb(255, 96, 96, 96);
    public bool CanPixelMap => true;
    public Color[,] AsPixelMap()
    {
        Color[,] result = new Color[1, 1];
        result[0, 0] = color;
        return result;
    }

    public FormatedChar AsChar() => new  FormatedChar
        {
            forgroundColor = color,
            backgroundColor = color,
            Character = '-'
        };
    
}
