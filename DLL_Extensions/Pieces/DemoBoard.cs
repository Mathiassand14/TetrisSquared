using System.Drawing;
using TetrisSquared.Tetris;
using TetrisSquared.UI;

namespace DLL_Extensions.Pieces;

// public sealed class DemoBoard(IBlock regular) : IPiece
// {
//     public string Name => "Terminal demo";

//     public RotatePoint RotatePoint => new(size: new Vector2u(Blocks.GetLength(0), Blocks.GetLength(1)));
//     public bool IsRecursive => true;
//     public bool CanPixelMap => Blocks
//         .Cast<IBlock?>()
//         .All(block => block is null || block.CanPixelMap);

//     public IBlock?[,] Blocks { get; } = new IBlock?[,]
//     {
//         { regular, regular },
//         { regular, regular }
//     };

//     public FormatedChar AsChar() =>
//         throw new NotSupportedException("Pieces are drawn through their child blocks.");

//     public int[,] AsPixelMap()
//     {
//         int[,] result = new int[Blocks.GetLength(0), Blocks.GetLength(1)];
//         for (int x = 0; x < Blocks.GetLength(0); x++)
//         {
//             for (int y = 0; y < Blocks.GetLength(1); y++)
//                 result[x, y] = Blocks[x, y]?.AsPixelMap()[0, 0] ?? Color.Black.ToHex();
//         }
//         return result;
//     }

//     public Tuple<int, int, IDrawable?>[] GetChildren()
//     {
//         var result = new List<Tuple<int, int, IDrawable?>>();
//         for (int x = 0; x < Blocks.GetLength(0); x++)
//         {
//             for (int y = 0; y < Blocks.GetLength(1); y++)
//             {
//                 if (Blocks[x, y] is { } block)
//                     result.Add(new(x, y, block));
//             }
//         }
//         return result.ToArray();
//     }
// }
