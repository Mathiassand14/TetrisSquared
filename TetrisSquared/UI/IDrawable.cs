namespace TetrisSquared.UI;

public interface IDrawable
{
    public bool IsRecursive { get; }
    public bool CanPixelMap { get; }
    public int[][] AsPixelMap();
    public FormatedChar AsChar();
    /**
    * Returns an array of tuples representing the recursive structure of the drawable.
    * Each tuple contains the x and y offsets 0,0 is top left corner.
    */
    public Tuple<int, int, IDrawable>[] GetChildren();
}