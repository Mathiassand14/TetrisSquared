using System.Drawing;
using TetrisSquared.Tetris;
using TetrisSquared.UI;

namespace DLL_Extensions.Blocks;

public sealed class EmptyBlock : IBlock
{
    public BlockType Type => BlockType.Empty;

    public string Name => "Empty";

    private Color color =  Color.FromArgb(255, 57, 57, 57);
    
    public int[,] AsPixelMap()
    {
        int[,] result = new int[1, 1];
        result[0, 0] = color.ToHex();
        return result;
    }

    public FormatedChar AsChar() => new  FormatedChar
        {
            forgroundColor = color.ToRgb(),
            backgroundColor = color.ToRgb(),
            Character = '.'
        };
    

    public Tuple<int, int, IDrawable?>[] GetChildren() => [];
    
}
