using TetrisSquared.Tetris;
using TetrisSquared.UI;

namespace OpenMaui.GUI;

public sealed class MauiWithKeyboard : IUI
{
    private readonly MauiWindow window = new(true);

    public string Name => "OpenMaui Keyboard";
    public bool Alive => window.Alive;
    public bool Create(Actions actions, int width = -1, int height = -1) => window.Create(actions, width, height);
    public bool Draw(Render render) => window.Draw(render);
    public bool Destroy() => window.Destroy();
}
