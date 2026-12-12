using TetrisSquared.Tetris;
using TetrisSquared.UI;

namespace OpenMaui.GUI;

/// <summary>
/// Starts an independent GUI process only when Create is called.
/// Deploy the complete OpenMaui build output alongside this assembly.
/// </summary>
public sealed class MauiWithButton : IUI
{
    private readonly MauiWindow window = new(false);

    public string Name => "OpenMaui";
    public bool Alive => window.Alive;
    public bool Create(Actions actions, int width = -1, int height = -1) => window.Create(actions, width, height);
    public bool Draw(Render render) => window.Draw(render);
    public bool Destroy() => window.Destroy();
}
