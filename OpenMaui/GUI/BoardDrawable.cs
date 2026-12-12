using Microsoft.Maui.Graphics;
using TetrisSquared.UI;
using SDColor = System.Drawing.Color;
namespace OpenMaui.GUI;

public sealed class BoardDrawable : IDrawable
{
    private sealed record Cell(FormatedChar? Character, Color[,]? Pixels);

    private Cell?[][] cells = Array.Empty<Cell?[]>();
    private float cellSize = 24;

    public void Configure(int columns, int rows, float size = 24)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
        SetCellSize(size);
        cells = new Cell?[columns][];
        for (int x = 0; x < columns; x++)
            cells[x] = new Cell?[rows];
    }

    public void SetCellSize(float size)
    {
        if (!float.IsFinite(size) || size <= 0)
            throw new ArgumentOutOfRangeException(nameof(size));
        cellSize = size;
    }

    public void SetCharacter(int x, int y, FormatedChar character)
    {
        ValidatePosition(x, y);
        cells[x][y] = new(character, null);
    }

    public void SetPixels(int x, int y, SDColor[,] pixels)
    {
        Color[,] converted = new Color[pixels.GetLength(0), pixels.GetLength(1)];
        for (int i = 0; i < pixels.GetLength(0); i++)
            for (int j = 0; j < pixels.GetLength(1); j++)
                converted[i, j] = Color.FromRgba(pixels[i, j].R, pixels[i, j].G, pixels[i, j].B, pixels[i, j].A);
        SetPixels(x, y, converted);
    }
    
    public void SetPixels(int x, int y, Color[,] pixels)
    {
        ValidatePosition(x, y);
        ArgumentNullException.ThrowIfNull(pixels);
        if (pixels.GetLength(0) == 0 || pixels.GetLength(1) == 0)
            throw new ArgumentException("Pixel arrays must have a nonzero width and height.", nameof(pixels));
        Color[,] snapshot = (Color[,])pixels.Clone();
        foreach (Color color in snapshot)
            ArgumentNullException.ThrowIfNull(color, nameof(pixels));
        cells[x][y] = new(null, snapshot);
    }
    public void ClearCell(int x, int y)
    {
        ValidatePosition(x, y);
        cells[x][y] = null;
    }
    public void ClearBoard()
    {
        Array.ForEach(cells, Array.Clear);
    }

    private void ValidatePosition(int x, int y)
    {
        if (x < 0 || x >= cells.Length)
            throw new ArgumentOutOfRangeException(nameof(x));
        if (y < 0 || y >= cells[0].Length)
            throw new ArgumentOutOfRangeException(nameof(y));
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.SaveState();
        try
        {
            canvas.FillColor = Colors.Black;
            canvas.FillRectangle(0, 0, cells.Length * cellSize, cells[0].Length * cellSize);
            canvas.FontSize = cellSize * 0.75f;
            canvas.StrokeColor = Colors.DarkGray;
            canvas.StrokeSize = 1;

            for (int x = 0; x < cells.Length; x++)
            {
                for (int y = 0; y < cells[0].Length; y++)
                {
                    float left = x * cellSize;
                    float top = y * cellSize;
                    Cell? cell = cells[x][y];
                    if (cell is not null)
                    {
                        SDColor fillColor = cell.Character?.backgroundColor ?? SDColor.Black;
                        canvas.FillColor = Color.FromRgba(fillColor.R, fillColor.G, fillColor.B, fillColor.A);
                        if (cell.Pixels is null)
                            canvas.FillRectangle(left, top, cellSize, cellSize);
                        if (cell.Pixels is { } pixels)
                        {
                            float pixelWidth = cellSize / pixels.GetLength(0);
                            float pixelHeight = cellSize / pixels.GetLength(1);
                            for (int px = 0; px < pixels.GetLength(0); px++)
                                for (int py = 0; py < pixels.GetLength(1); py++)
                                {
                                    Color pixelColor = pixels[px, py];
                                    canvas.FillColor = pixelColor;
                                    canvas.FillRectangle(left + px * pixelWidth, top + py * pixelHeight,
                                        pixelWidth, pixelHeight);
                                    
                                }
                        }
                        else
                        {
                            SDColor FontColor = cell.Character?.forgroundColor ?? SDColor.White;
                            canvas.FontColor = Color.FromRgba(FontColor.R, FontColor.G, FontColor.B, FontColor.A);
                            canvas.DrawString(cell.Character?.Character.ToString() ?? "⚠", left, top, cellSize, cellSize,
                                HorizontalAlignment.Center, VerticalAlignment.Center);
                        }
                    }
                }
            }
            for (int x = 0; x <= cells.Length; x++)
                canvas.DrawLine(x * cellSize, 0, x * cellSize, cells[0].Length * cellSize);
            for (int y = 0; y <= cells[0].Length; y++)
                canvas.DrawLine(0, y * cellSize, cells.Length * cellSize, y * cellSize);
        }
        finally
        {
            canvas.RestoreState();
        }
    }
}
