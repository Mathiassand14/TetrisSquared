using System.Drawing;
using TetrisSquared.UI;

namespace TetrisSquared.Tetris;



public interface IPiece : IDrawable
{
    IBlock?[,] Blocks { get; }
    string Name { get; }
    RotatePoint RotatePoint => new RotatePoint(size: new Vector2u(Blocks.GetLength(0), Blocks.GetLength(1)));
    FormatedChar IDrawable.AsChar() =>
        throw new NotSupportedException("Pieces are drawn through their child blocks.");
    
    bool IDrawable.IsRecursive => true;
    bool IDrawable.CanPixelMap => Blocks
        .Cast<IBlock?>()
        .All(block => block is null || block.CanPixelMap);
    
    int[,] IDrawable.AsPixelMap()
    {
        int[,] result = new int[Blocks.GetLength(0), Blocks.GetLength(1)];
        for (int i = 0; i < Blocks.GetLength(0); i++)
        {
            for (int j = 0; j < Blocks.GetLength(1); j++)
            {
                result[i, j] = Blocks[i, j]?.AsPixelMap()[0,0] ?? Color.Black.ToHex();
            }
        }
        return result;
    }

    Tuple<int, int, IDrawable?>[] IDrawable.GetChildren()
    {
        var result = new List<Tuple<int, int, IDrawable?>>();
        for (int i = 0; i < Blocks.GetLength(0); i++)
        {
            for (int j = 0; j < Blocks.GetLength(1); j++)
            {
                if (Blocks[i, j] != null)
                    result.Add(new (i, j, Blocks[i, j]));
            }
        }
        return result.ToArray();
    }
}
