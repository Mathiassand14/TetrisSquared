using TetrisSquared.Tetris;

namespace TetrisSquared.UI;

public abstract class UIX
{
    public required Actions Actions;
    public required bool CanUsePixelMap;
    public required string name;
    /**
       * it is optional and may be null when not combining to stdInput.
       * Input readers must support cancellation of pending asynchronous reads, when present.
    */

    public TextReader? Input { get; protected set; }
    /**
        Create should initialize the screen and return true if successful.
    */
    public abstract bool Create();
    /**
        Destroy should clean up the screen and return true if successful.
    */
    public abstract bool Destroy();
    /**
        Alive should return true if the screen is currently active and can be rendered to.
    */
    public abstract bool Alive();
    /**
        Draw should render the content at the specified coordinates and return true if successful.
    */
    public abstract bool Draw(FormatedChar fc, int x, int y);
    /**
        Draw should render the content at the specified coordinates and return true if successful.
    */
    public abstract bool Draw(int[][] bitmap, int x, int y);
    /**
        Clear should clear the entire screen and return true if successful.
    */
    public abstract bool Clear();
    /**
        Clear should clear the specified space and return true if successful.
    */
    public abstract bool Clear(int x,int y);

}