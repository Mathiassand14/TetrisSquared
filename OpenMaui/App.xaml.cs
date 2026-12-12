namespace OpenMaui;

public partial class App : Application
{
    private readonly GUI.GuiConnection? connection;

    public App() : this(null) { }

    internal App(GUI.GuiConnection? connection)
    {
        this.connection = connection;
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        GUI.MainPage page = new(connection?.Actions ?? new TetrisSquared.UI.Actions(), connection?.Keyboard ?? false);
        Window window = new(page);
        if (connection?.Keyboard == true)
        {
            window.Activated += (_, _) => page.FocusBoard();
            window.Deactivated += (_, _) => page.StopKeyboardInput();
            window.Destroying += (_, _) => page.StopKeyboardInput();
        }
        if (connection is not null)
        {
            bool started = false;
            window.Created += async (_, _) =>
            {
                if (started)
                    return;
                started = true;
                page.ConfigureBoard(connection.Width, connection.Height);
                await connection.RunAsync(page);
                await window.Dispatcher.DispatchAsync(() => CloseWindow(window));
            };
            window.Destroying += (_, _) => connection.Dispose();
        }
        return window;
    }
}
