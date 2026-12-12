using TetrisSquared.Tetris;
using TetrisSquared.UI;

namespace OpenMaui.GUI;

internal sealed record CellFrame(char Character, int Foreground, int Background, int[][]? Pixels);

internal sealed record CellChange(int X, int Y, CellFrame? Cell);

internal sealed record BoardFrame(int Columns, int Rows, string Name, CellChange[] Changes)
{
    public static BoardFrame FromRender(Render render, IBlock?[,]? last = null)
    {
        IBlock?[,] blocks = render.Blocks;
        int columns = blocks.GetLength(0);
        int rows = blocks.GetLength(1);
        bool sameSize = last?.GetLength(0) == columns && last.GetLength(1) == rows;
        IEnumerable<CellChange> changes =
            from x in Enumerable.Range(0, columns)
            from y in Enumerable.Range(0, rows)
            where !sameSize || !ReferenceEquals(blocks[x, y], last![x, y])
            select new CellChange(x, y, ToCell(blocks[x, y]));
        return new(columns, rows, render.Name, [.. changes]);
    }

    private static CellFrame? ToCell(IBlock? block)
    {
        if (block is null)
            return null;
        if (!block.CanPixelMap)
        {
            FormatedChar character = block.AsChar();
            return new(character.Character, character.forgroundColor.ToArgb(),
                character.backgroundColor.ToArgb(), null);
        }

        System.Drawing.Color[,] source = block.AsPixelMap();
        if (source.GetLength(0) == 0 || source.GetLength(1) == 0)
            throw new InvalidDataException("A block's pixel map must have a nonzero width and height.");
        int[][] pixels = new int[source.GetLength(0)][];
        for (int px = 0; px < source.GetLength(0); px++)
        {
            pixels[px] = new int[source.GetLength(1)];
            for (int py = 0; py < source.GetLength(1); py++)
                pixels[px][py] = source[px, py].ToArgb();
        }
        return new('\0', 0, 0, pixels);
    }
}

internal enum GuiAction
{
    Left, FineLeft, Right, FineRight, Down, FineDown,
    RotateLeft, RotateRight, Hold, Drop, Place, Pause, Save, Load, Quit
}

internal static class GuiActionDispatcher
{
    public static void Trigger(GuiAction action, Actions actions)
    {
        switch (action)
        {
            case GuiAction.Left: actions.TriggerLeft(); break;
            case GuiAction.FineLeft: actions.TriggerLeft(true); break;
            case GuiAction.Right: actions.TriggerRight(); break;
            case GuiAction.FineRight: actions.TriggerRight(true); break;
            case GuiAction.Down: actions.TriggerDown(); break;
            case GuiAction.FineDown: actions.TriggerDown(true); break;
            case GuiAction.RotateLeft: actions.TriggerRotateLeft(); break;
            case GuiAction.RotateRight: actions.TriggerRotateRight(); break;
            case GuiAction.Hold: actions.TriggerHold(); break;
            case GuiAction.Drop: actions.TriggerDrop(); break;
            case GuiAction.Place: actions.TriggerPlaceHere(); break;
            case GuiAction.Pause: actions.TriggerPause(); break;
            case GuiAction.Save: actions.TriggerSave(); break;
            case GuiAction.Load: actions.TriggerLoad(); break;
            case GuiAction.Quit: actions.TriggerQuit(); break;
            default: throw new InvalidDataException($"Unknown OpenMaui action: {action}.");
        }
    }
}
