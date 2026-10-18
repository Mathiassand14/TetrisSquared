#pragma warning disable IDE0130 // Namespace does not match folder structure
using TetrisSquared.Tetris;

namespace DLL_Extensions.Example.Block
#pragma warning restore IDE0130 // Namespace does not match folder structure
{
    class Block_example : TetrisSquared.Tetris.IBlock
    {
        public BlockType Type => throw new NotImplementedException();

        public string Name => throw new NotImplementedException();
    }
}
