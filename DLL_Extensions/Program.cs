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
        public static Options? Options => null;
    }
}
