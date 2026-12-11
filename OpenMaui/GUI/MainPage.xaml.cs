using TetrisSquared.UI;
using Color = System.Drawing.Color;

namespace OpenMaui.GUI;

public partial class MainPage : ContentPage
{
    private readonly BoardDrawable board = new();
    private int columns;
    private int rows;
    public Actions Actions { get; }

    public MainPage() : this(new Actions()) { }

    public MainPage(Actions actions)
    {
        ArgumentNullException.ThrowIfNull(actions);
        Actions = actions;
        InitializeComponent();
        BoardView.Drawable = board;
        ConfigureBoard(10, 20);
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
