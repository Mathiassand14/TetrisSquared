using TetrisSquared.Tetris;
using Pickers = TetrisSquared.Pickers;
using IBlock = TetrisSquared.Tetris.IBlock;
using IPiece = TetrisSquared.Tetris.IPiece;
using IDrawable = TetrisSquared.UI.IDrawable;
using FormatedChar = TetrisSquared.UI.FormatedChar;
namespace DLL_Extensions.Default
{
    public class Block_example : IBlock
    {
        public Block_example()
        {
            byte[][] colors = FormatedChar.GetRandomStrongColors();
            Character = (char)Random.Shared.Next('A', 'Z' + 1);
            forgroundColor = colors[0];
            backgroundColor = colors[1];
        }
        BlockType IBlock.Type => BlockType.Regular;
        string IBlock.Name => "Block_example";
        bool IDrawable.IsRecursive => false;
        bool IDrawable.CanPixelMap => false;
        private readonly char Character;
        private readonly byte[] forgroundColor;
        private readonly byte[] backgroundColor;
        FormatedChar IDrawable.AsChar()
        {
            return new FormatedChar(Character, forgroundColor, backgroundColor);
        }

        int[,] IDrawable.AsPixelMap()
        {
            throw new NotImplementedException();
        }

        public Tuple<int, int, IDrawable?>[] GetChildren()
        {
            throw new NotImplementedException();
        }

    }
    public class Piece_example : IPiece
    {
        public IBlock? usedBlock;
        private readonly IBlock?[,] Blocks;
        IBlock?[,] IPiece.Blocks => Blocks;
        string IPiece.Name => "Piece_example";
        RotatePoint IPiece.RotatePoint => new(0, 0);

        bool IDrawable.IsRecursive => throw new NotImplementedException();

        bool IDrawable.CanPixelMap => throw new NotImplementedException();
        public Piece_example()
        {
            while (usedBlock == null || usedBlock.Type != BlockType.Regular){
                usedBlock = Pickers.Block.GetItemInstance();
            }
            Blocks = new IBlock?[,] {
                {usedBlock, null},
                {usedBlock, null},
                {usedBlock,usedBlock}
            };
        }
        Tuple<int, int, IDrawable?>[] IDrawable.GetChildren()
        {
            // Create an array of tuples representing the children of this drawable.
            Tuple<int, int, IDrawable>[] ret =
            [
                new(0, 0, ((IPiece)this).Blocks[0,0] ?? throw new InvalidOperationException("Block is null.")),
                new(1, 0, ((IPiece)this).Blocks[1,0] ?? throw new InvalidOperationException("Block is null.")),
                new(2, 0, ((IPiece)this).Blocks[2,0] ?? throw new InvalidOperationException("Block is null.")),
                new(2, 1, ((IPiece)this).Blocks[2,1] ?? throw new InvalidOperationException("Block is null."))
            ];
            return ret;
        }
        int[,] IDrawable.AsPixelMap() => throw new NotImplementedException();
    }
}
