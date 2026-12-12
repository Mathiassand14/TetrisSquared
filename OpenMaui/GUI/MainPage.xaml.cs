using TetrisSquared.UI;
using Microsoft.Maui.Platform;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Platform.Linux;
using IDisplayWindow = Microsoft.Maui.Platform.Linux.Services.IDisplayWindow;
using Color = System.Drawing.Color;

namespace OpenMaui.GUI;

public partial class MainPage : ContentPage
{
    private readonly BoardDrawable board = new();
    private readonly Dictionary<Key, (GuiAction Action, long NextRepeat)> heldKeys = new();
    private readonly IDispatcherTimer? keyRepeatTimer;
    private SkiaView? keyboardView;
    private IDisplayWindow? keyboardWindow;
    private int columns;
    private int rows;
    public Actions Actions { get; }

    public MainPage() : this(new Actions()) { }

    public MainPage(Actions actions) : this(actions, false) { }

    internal MainPage(Actions actions, bool keyboard)
    {
        ArgumentNullException.ThrowIfNull(actions);
        Actions = actions;
        InitializeComponent();
        if (keyboard)
        {
            PageGrid.Children.Remove(ButtonsPanel);
            PageGrid.RowDefinitions.RemoveAt(1);
            PageGrid.RowSpacing = 0;
            keyRepeatTimer = Dispatcher.CreateTimer();
            keyRepeatTimer.Interval = TimeSpan.FromMilliseconds(20);
            keyRepeatTimer.Tick += OnKeyRepeat;
            BoardView.HandlerChanged += OnBoardHandlerChanged;
            BoardView.Unloaded += OnKeyboardFocusLost;
        }
        BoardView.Drawable = board;
        ConfigureBoard(10, 20);
    }

    private void OnBoardHandlerChanged(object? sender, EventArgs e)
    {
        StopKeyboardInput();
        if (keyboardWindow is not null)
        {
            keyboardWindow.FocusLost -= OnKeyboardFocusLost;
            keyboardWindow = null;
        }
        if (keyboardView is not null)
        {
            keyboardView.KeyDown -= OnKeyDown;
            keyboardView.KeyUp -= OnKeyUp;
            keyboardView.FocusLost -= OnKeyboardFocusLost;
        }
        keyboardView = BoardView.Handler?.PlatformView as SkiaView;
        if (keyboardView is not null)
        {
            keyboardView.IsFocusable = true;
            keyboardView.KeyDown += OnKeyDown;
            keyboardView.KeyUp += OnKeyUp;
            keyboardView.FocusLost += OnKeyboardFocusLost;
            BoardView.SizeChanged -= OnBoardFocusSizeChanged;
            BoardView.SizeChanged += OnBoardFocusSizeChanged;
        }
    }

    internal bool FocusBoard()
    {
        bool focused = BoardView.Focus();
        if (focused && keyboardWindow is null && keyboardView is not null)
        {
            // OpenMaui's primary window does not raise MAUI Deactivated.
            keyboardWindow = LinuxApplication.Current?.WindowContexts
                .FirstOrDefault(context => ReferenceEquals(context.MauiWindow, Window))?.DisplayWindow;
            if (keyboardWindow is not null)
                keyboardWindow.FocusLost += OnKeyboardFocusLost;
        }
        return focused;
    }

    private void OnBoardFocusSizeChanged(object? sender, EventArgs e)
    {
        if (FocusBoard())
            BoardView.SizeChanged -= OnBoardFocusSizeChanged;
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        bool shift = (e.Modifiers & KeyModifiers.Shift) != 0;
        GuiAction? action = e.Key switch
        {
            Key.Space => GuiAction.Drop,
            Key.Enter or Key.NumPadEnter => GuiAction.Place,
            Key.C => GuiAction.Hold,
            Key.P => GuiAction.Pause,
            Key.Escape => GuiAction.Quit,
            Key.W or Key.E => GuiAction.RotateRight,
            Key.Q => GuiAction.RotateLeft,
            Key.A => GuiAction.Left,
            Key.S => GuiAction.Down,
            Key.D => GuiAction.Right,
            Key.F5 => GuiAction.Save,
            Key.L => GuiAction.Load,
            Key.Up => shift ? GuiAction.RotateLeft : GuiAction.RotateRight,
            Key.Down => shift ? GuiAction.FineDown : GuiAction.Down,
            Key.Left => shift ? GuiAction.FineLeft : GuiAction.Left,
            Key.Right => shift ? GuiAction.FineRight : GuiAction.Right,
            _ => null
        };
        if (action is { } mapped)
        {
            e.Handled = true;
            // Ignore native auto-repeat; the dispatcher timer repeats held keys.
            if (heldKeys.TryAdd(e.Key, (mapped, Environment.TickCount64 + 300)))
            {
                GuiActionDispatcher.Trigger(mapped, Actions);
                keyRepeatTimer?.Start();
            }
        }
    }

    private void OnKeyUp(object? sender, KeyEventArgs e)
    {
        if (heldKeys.Remove(e.Key))
            e.Handled = true;
        if (heldKeys.Count == 0)
            keyRepeatTimer?.Stop();
    }

    private void OnKeyRepeat(object? sender, EventArgs e)
    {
        long now = Environment.TickCount64;
        foreach (Key key in heldKeys.Keys.ToArray())
        {
            var held = heldKeys[key];
            if (now < held.NextRepeat)
                continue;
            heldKeys[key] = (held.Action, now + 60);
            GuiActionDispatcher.Trigger(held.Action, Actions);
        }
    }

    private void OnKeyboardFocusLost(object? sender, EventArgs e) => StopKeyboardInput();

    internal void StopKeyboardInput()
    {
        keyRepeatTimer?.Stop();
        heldKeys.Clear();
    }

    public void ConfigureBoard(int columns, int rows, float cellSize = 24)
    {
        EnsureUiThread();
        board.Configure(columns, rows, cellSize);
        this.columns = columns;
        this.rows = rows;
        BoardView.WidthRequest = columns * (double)cellSize;
        BoardView.HeightRequest = rows * (double)cellSize;
        UpdateBoardSize();
        BoardView.Invalidate();
    }

    private void OnBoardAreaSizeChanged(object sender, EventArgs e) => UpdateBoardSize();

    private void UpdateBoardSize()
    {
        if (columns == 0 || rows == 0 || BoardArea.Width <= 0 || BoardArea.Height <= 0)
            return;

        float cellSize = (float)Math.Min(BoardArea.Width / columns, BoardArea.Height / rows);
        board.SetCellSize(cellSize);
        BoardView.WidthRequest = columns * (double)cellSize;
        BoardView.HeightRequest = rows * (double)cellSize;
        BoardView.Invalidate();
    }

    internal void ApplyFrame(BoardFrame frame)
    {
        EnsureUiThread();
        if (frame.Columns < 0 || frame.Rows < 0 || frame.Cells is null ||
            frame.Cells.Length != frame.Columns ||
            frame.Cells[0].Length != frame.Rows)
            throw new InvalidDataException("OpenMaui frame dimensions do not match its cells.");
        Title = frame.Name;
        if (frame.Columns == 0 || frame.Rows == 0)
        {
            ClearBoard();
            return;
        }
        if (columns != frame.Columns || rows != frame.Rows)
            ConfigureBoard(frame.Columns, frame.Rows);
        for (int x = 0; x < frame.Columns; x++)
            for (int y = 0; y < frame.Rows; y++)
            {
                CellFrame? cell = frame.Cells[x][y];
                if (cell is null)
                    board.ClearCell(x, y);
                else if (cell.Pixels is { } pixels)
                {
                    if (pixels.Length == 0 || pixels[0].Length == 0)
                        throw new InvalidDataException("OpenMaui pixel maps must be nonempty and rectangular.");
                    Color[,] colors = new Color[pixels.Length, pixels[0].Length];
                    for (int px = 0; px < pixels.Length; px++)
                        for (int py = 0; py < pixels[0].Length; py++)
                            colors[px, py] = Color.FromArgb(pixels[px][py]);
                    board.SetPixels(x, y, colors);
                }
                else
                    board.SetCharacter(x, y, new FormatedChar(cell.Character,
                        Color.FromArgb(cell.Foreground), Color.FromArgb(cell.Background)));
            }
        BoardView.Invalidate();
    }

    public void SetCharacter(int x, int y, FormatedChar character)
    {
        EnsureUiThread();
        board.SetCharacter(x, y, character);
        BoardView.Invalidate();
    }

    public void SetPixels(int x, int y, Color[,] pixels)
    {
        EnsureUiThread();
        board.SetPixels(x, y, pixels);
        BoardView.Invalidate();
    }
    public void ClearCell(int x, int y)
    {
        EnsureUiThread();
        board.ClearCell(x, y);
        BoardView.Invalidate();
    }
    public void ClearBoard()
    {
        EnsureUiThread();
        board.ClearBoard();
        BoardView.Invalidate();
    }

    private void EnsureUiThread()
    {
        if (Dispatcher.IsDispatchRequired)
            throw new InvalidOperationException("Update the board on the UI thread using Dispatcher.Dispatch.");
    }

    private void OnActionClicked(object sender, EventArgs e)
    {
        switch (((Button)sender).CommandParameter)
        {
            case "left": Actions.TriggerLeft(); break;
            case "right": Actions.TriggerRight(); break;
            case "down": Actions.TriggerDown(); break;
            case "rotate_left": Actions.TriggerRotateLeft(); break;
            case "rotate_right": Actions.TriggerRotateRight(); break;
            case "hold": Actions.TriggerHold(); break;
            case "drop": Actions.TriggerDrop(); break;
            case "place": Actions.TriggerPlaceHere(); break;
            case "pause": Actions.TriggerPause(); break;
            case "save": Actions.TriggerSave(); break;
            case "load": Actions.TriggerLoad(); break;
            case "quit": Actions.TriggerQuit(); break;
            default: throw new InvalidOperationException("Unknown game button action.");
        }
    }
}
