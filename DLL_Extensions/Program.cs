using TetrisSquared.controller;
using TetrisSquared.Tetris;
#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace DLL_Extensions.Example.Block
#pragma warning restore IDE0130 // Namespace does not match folder structure
{
    class Block_example : IBlock
    {
        BlockType IBlock.Type => BlockType.Regular;
        string IBlock.Name => "Block_example";
        public static Options? Options => new Options(new[] {Options_e.Single_Character}, new[]{Options_e.Single_Character,Options_e.Single_Color_Characture});
    }
}
#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace DLL_Extensions.Example.Piece
#pragma warning restore IDE0130 // Namespace does not match folder structure
{
    using Pickers = TetrisSquared.Pickers;
    class Piece_example : IPiece
    {
        public IBlock? usedBlock;
        IBlock?[,] IPiece.Blocks {get {
            while (usedBlock == null || usedBlock.Type != BlockType.Regular){
                usedBlock = Pickers.Block.GetItemInstance();
            }
            return new IBlock?[,] {
                {usedBlock, null},
                {usedBlock, null},
                {usedBlock,usedBlock}
                };
        }}
        string IPiece.Name => "Piece_example";
        RotatePoint IPiece.RotatePoint => new RotatePoint(0, 0);
        public static Options? Options => null;
    }
}
#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace DLL_Extensions.Example.UI
#pragma warning restore IDE0130 // Namespace does not match folder structure
{

}