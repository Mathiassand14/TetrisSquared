using TetrisSquared.controller;
namespace TetrisSquared.Tetris;


public interface IBlock
{
    BlockType Type { get; }
    string Name { get; }
    public static virtual Options? Options => null;
}
