using System.Collections.Concurrent;
using TetrisSquared.Tetris;

namespace TetrisSquared.UI;
static class Manager
{
    private static readonly Dictionary<Guid, IUI?> screens = [];
    private static IUI? GetScreen(Guid id, bool exceptionOnInvalid = true)
    {
        IUI? screen;
        lock (screens)
        {
            if (!screens.TryGetValue(id, out screen) || screen == null)
            {
                if (exceptionOnInvalid)
                    throw new KeyNotFoundException($"Screen ID {id} does not exist or has been destroyed.");
                return null;
            }
        }

        if (screen != null && !screen.Alive && exceptionOnInvalid)
            throw new InvalidOperationException($"Screen {id} is not alive.");
        return screen;
    }
    public static Guid AddScreen(Actions actions, IUI? screen = null)
    {
        screen ??= Pickers.UI.GetItemInstance() ?? throw new InvalidOperationException("Failed to get a UI instance.");
        if (!screen.Create(actions))
            throw new InvalidOperationException($"Failed to create screen: {screen.Name} from {screen.GetType().Namespace}");
        lock (screens)
        {
            Guid id;
            do
            {
                id = Guid.NewGuid();
            } while (!screens.TryAdd(id, screen));
            return id;
        }
    }
    public static bool Draw(Guid id, Render render)
    {
        IUI? screen = GetScreen(id);
        if (screen == null)
            return false;
        return screen.Draw(render);
    }
    /**
        return true when screen nolonger alive or does not exist.
    */
    public static bool Destroy(Guid id)
    {
        IUI? screen = GetScreen(id, false);
        if (screen == null)
            return true;
        if (!screen.Destroy())
            return false;
        if (screen.Alive)
            return false;
        lock (screens)
            screens[id] = null;
        return true;
    }
}