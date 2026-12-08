using System.Collections.Concurrent;
using TetrisSquared.Tetris;

namespace TetrisSquared.UI;

public interface IUI
{
    // IUI MUST:
    /*
       * use the static Actions class
    */
    string Name { get; }
    bool Alive { get; }
    bool Destroy();
    bool Create(Actions actions, int width = -1, int height = -1);
    bool Draw (Render render);
}