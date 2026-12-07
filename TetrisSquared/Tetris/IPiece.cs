using System.Runtime.CompilerServices;
using TetrisSquared.controller;

namespace TetrisSquared.Tetris;



public interface IPiece
{
    IBlock?[,] Blocks { get; }
    string Name { get; }
    RotatePoint RotatePoint
    {
        get
        {
            int width = Blocks.GetLength(0);
            int height = Blocks.GetLength(1);
            float x = (width - 1) / 2f;
            float y = (height - 1) / 2f;
            if (x % 1f != y % 1f)
            {
                if (width > height)
                    y += 0.5f;
                else
                    x += 0.5f;
            }

            return new RotatePoint((x, y));
        }
    }
    static virtual Options? Options => null;
}
