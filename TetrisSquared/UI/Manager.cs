using TetrisSquared.Tetris;

namespace TetrisSquared.UI;
static class Manager
{
    private static readonly List<UIX?> screens = [];
    private static int memIndex = -1;
    private static UIX? memScreen = null;
    private static UIX? GetScreen(int index, bool exceptionOnInvalid = true)
    {
        UIX? screen;
        try
        {
            if (index == memIndex && memScreen != null && memScreen.Alive())
                return memScreen;
            
            if (index < 0 || index >= screens.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Invalid screen index.");
            
            screen = screens[index] ?? throw new InvalidOperationException("Screen is dead.");
            if (screen.Alive())
                memIndex = index;
                memScreen = screen;
        }
        catch
        {
            if (exceptionOnInvalid)
                throw;
            else
                screen = null;
        }

        if (screen == null && exceptionOnInvalid)
            throw new InvalidOperationException("Screen is null.");
        if (screen != null && !screen.Alive() && exceptionOnInvalid)
            throw new InvalidOperationException("Screen is not alive.");
        return screen;
    }
    public static int AddScreen(UIX? screen = null)
    {
        screen ??= Pickers.UI.GetItemInstance() ?? throw new InvalidOperationException("Failed to get a UI instance.");
        screens.Add(screen);
        if (!screen.Create())
            throw new InvalidOperationException($"Failed to create screen: {screen.name} from {screen.GetType().Namespace}");
        return screens.Count - 1;
    }
    public static Actions GetActions(int index)
    {
        UIX screen = GetScreen(index) ?? throw new InvalidOperationException("screen getter failed.");
        return screen.Actions;
    }
    public static bool Draw(int index, IDrawable source, int x, int y)
    {
        Console.WriteLine($"Drawing to screen {index} at ({x}, {y}) with source: {source.GetType().Name}");
        if (source.IsRecursive)
        {
            bool result = true;
            foreach (var (dx, dy, nested) in source.GetChildren())
            {
                result = Draw(index, nested, x + dx, y + dy);
            }
            return result;
        }
        UIX screen = GetScreen(index) ?? throw new InvalidOperationException("screen getter failed.");
        if (screen.CanUsePixelMap && source.CanPixelMap)
        {
            return screen.Draw(source.AsPixelMap(), x, y);
        }
        else
        {
            return screen.Draw(source.AsChar(), x, y);
        }
    }
    /**
        return true when screen nolonger alive or does not exist.
    */
    public static bool Destroy(int index)
    {
        UIX? screen = GetScreen(index, false);
        if (screen == null || !screen.Alive())
            return true;
        bool result = screen.Destroy();
        return result && !screen.Alive();
    }
}