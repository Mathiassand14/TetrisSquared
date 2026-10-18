using TetrisSquared.controller;
namespace TetrisSquared.Tetris;


public interface IBlock
{
    BlockType Type { get; }
    string Name { get; }
    static Options? Options { get; }
}
