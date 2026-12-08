namespace TetrisSquared.UI;

public interface IDrawable
{
    public bool CanPixelMap { get; }
    public int[,] AsPixelMap();
    public FormatedChar AsChar();
}