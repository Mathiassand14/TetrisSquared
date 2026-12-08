// using TetrisSquared.Tetris;
// using Pickers = TetrisSquared.Pickers;
// using IBlock = TetrisSquared.Tetris.IBlock;
// using IPiece = TetrisSquared.Tetris.IPiece;
// using IDrawable = TetrisSquared.UI.IDrawable;
// using FormatedChar = TetrisSquared.UI.FormatedChar;
// namespace DLL_Extensions.Default
// {
//     public class Block_example : IBlock
//     {
//         public Block_example()
//         {
//             byte[][] colors = FormatedChar.GetRandomStrongColors();
//             Character = (char)Random.Shared.Next('A', 'Z' + 1);
//             forgroundColor = colors[0];
//             backgroundColor = colors[1];
//         }
//         BlockType IBlock.Type => BlockType.Regular;
//         bool IDrawable.CanPixelMap => false;
//         private readonly char Character;
//         private readonly byte[] forgroundColor;
//         private readonly byte[] backgroundColor;
//         FormatedChar IDrawable.AsChar()
//         {
//             return new FormatedChar(Character, forgroundColor, backgroundColor);
//         }

//         int[,] IDrawable.AsPixelMap()
//         {
//             throw new NotImplementedException();
//         }

//         public Tuple<int, int, IDrawable?>[] GetChildren()
//         {
//             throw new NotImplementedException();
//         }

//     }
//     public class Piece_example : IPiece
//     {
//         public IBlock? usedBlock;
//         private readonly IBlock?[,] Blocks;
//         IBlock?[,] IPiece.Blocks => Blocks;
//         string IPiece.Name => "Piece_example";
//         RotatePoint IPiece.RotatePoint => new(0, 0);
//         public Piece_example()
//         {
//             while (usedBlock == null || usedBlock.Type != BlockType.Regular){
//                 usedBlock = Pickers.Block.GetItemInstance();
//             }
//             Blocks = new IBlock?[,] {
//                 {usedBlock, null},
//                 {usedBlock, null},
//                 {usedBlock,usedBlock}
//             };
//         }
//     }
// }
