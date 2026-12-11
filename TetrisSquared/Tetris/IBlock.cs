using System.Drawing;
using TetrisSquared.UI;
namespace TetrisSquared.Tetris;

public interface IBlock
{
    public BlockType Type { get; }
    public Color[,] AsPixelMap()
    {
        throw new NotImplementedException();
    }
    public bool CanPixelMap { get; }
    public FormatedChar AsChar();
}
