using System.Diagnostics;
using TetrisSquared.Pickers;
using TetrisSquared.Tetris;
using TetrisSquared.UI;

namespace TetrisSquared;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Starting TetrisSquared...");
        Actions actions = new Actions();
        
        PackageLoaderUI.Interractive();

        IPiece[] pieces = Piece.GetWithRule(); 
        Debug.WriteLine("Pieces:");
        foreach (var piece in pieces)
        {
            Debug.WriteLine(piece.Name);
        }

        Dictionary<string, Tuple<string[], Type>> OOB_rule = new Dictionary<string, Tuple<string[], Type>>
        {
            { "Type", new Tuple<string[], Type>([BlockType.OOB.ToString()], typeof(BlockType)) }
        };
        IBlock[] OOB = Block.GetWithRule(OOB_rule);
        
        Debug.WriteLine("OOB blocks:");
        foreach (var b in OOB)
        {
            Debug.WriteLine(b.Type);
        }

        Dictionary<string, Tuple<string[], Type>> Empty_rule = new Dictionary<string, Tuple<string[], Type>>
        {
            { "Type", new Tuple<string[], Type>([BlockType.Empty.ToString()], typeof(BlockType)) }
        };
        IBlock[] Empty = Block.GetWithRule(Empty_rule);
        Debug.WriteLine("Empty blocks:");
        foreach (var b in Empty)
        {
            Debug.WriteLine(b.Type);
        }
        
        Debug.WriteLine("UIs:");
        IUI[] UIs = Pickers.UI.GetWithRule();
        foreach (var ui in UIs)
        {
            Debug.WriteLine(ui.Name);
        }
        
        
        const ushort topLevel = 2;
        Board board = new(pieces, pieces[0], topLevel, Empty[0], OOB[0], 2,1, actions);

        Render?[]? r = board.Renders;

        Debug.WriteLine("Renders:");
        if (r is null)
        {
            Debug.WriteLine("No renders available.");
        }
        else
        {
            foreach (var render in r)
            {
                Debug.WriteLine(render);
            }
        }

        bool pause = false;
        bool quit = false;

        
        
        actions.Down += WhenPlaying<bool>(board.Down, () => pause);
        actions.Left += WhenPlaying<bool>(board.Left, () => pause);
        actions.Right += WhenPlaying<bool>(board.Right, () => pause);
        actions.Hold +=  WhenPlaying(board.Hold, () => pause);
        actions.Drop += WhenPlaying(board.Drop, () => pause);
        actions.PlaceHere += WhenPlaying(board.PlaceHere, () => pause);
        actions.RotateLeft += WhenPlaying(board.RotateLeft, () => pause);
        actions.RotateRight += WhenPlaying(board.RotateRight, () => pause);
        actions.Pause += () => { pause = !pause; };
        actions.Quit += () => { quit = true; };
        actions.Save += () => { };
        actions.Load += () => { };
        Dictionary<ushort, Guid> screens = [];
        while (!quit)
        {
            board.Update();
            if (pause) {}
            else
            {
                foreach (Render? render in r)
                {
                    if (render is null)
                        continue;
                    if (!screens.TryGetValue(render.Level, out Guid id))
                        screens[render.Level] = id = Manager.AddScreen(actions);
                    Manager.Draw(id, render);
                }
            }

            Thread.Sleep(16);
        }
        Manager.Destroy();

    }
    
    static Action WhenPlaying(Action action, Func<bool> isPaused)
    {
        return () =>
        {
            if (!isPaused())
                action();
        };
    }

    static Action<T> WhenPlaying<T>(Action<T> action, Func<bool> isPaused)
    {
        return value =>
        {
            if (!isPaused())
                action(value);
        };
    }
}
