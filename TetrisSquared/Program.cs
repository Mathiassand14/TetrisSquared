using System.Diagnostics;

namespace TetrisSquared;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Starting TetrisSquared...");
        UI.Actions actions = new UI.Actions();
        
        UI.PackageLoaderUI.Interractive();

        Tetris.IPiece[] pieces = Pickers.Piece.GetWithRule(); 
        Debug.WriteLine("Pieces:");
        foreach (var piece in pieces)
        {
            Debug.WriteLine(piece.Name);
        }

        Dictionary<string, Tuple<string[], Type>> OOB_rule = new Dictionary<string, Tuple<string[], Type>>
        {
            { "Type", new Tuple<string[], Type>([Tetris.BlockType.OOB.ToString()], typeof(Tetris.BlockType)) }
        };
        Tetris.IBlock[] OOB = Pickers.Block.GetWithRule(OOB_rule);
        
        Debug.WriteLine("OOB blocks:");
        foreach (var b in OOB)
        {
            Debug.WriteLine(b.Type);
        }

        Dictionary<string, Tuple<string[], Type>> Empty_rule = new Dictionary<string, Tuple<string[], Type>>
        {
            { "Type", new Tuple<string[], Type>([Tetris.BlockType.Empty.ToString()], typeof(Tetris.BlockType)) }
        };
        Tetris.IBlock[] Empty = Pickers.Block.GetWithRule(Empty_rule);
        Debug.WriteLine("Empty blocks:");
        foreach (var b in Empty)
        {
            Debug.WriteLine(b.Type);
        }
        
        Debug.WriteLine("UIs:");
        UI.IUI[] UIs = Pickers.UI.GetWithRule();
        foreach (var ui in UIs)
        {
            Debug.WriteLine(ui.Name);
        }
        
        
        const ushort topLevel = 2;
        Tetris.Board board = new(pieces, pieces[0], topLevel, Empty[0], OOB[0], 2,1, actions);

        var r = board.Renders;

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
                foreach (Tetris.Render? render in r)
                {
                    if (render is null)
                        continue;
                    if (!screens.TryGetValue(render.Level, out Guid id))
                        screens[render.Level] = id = UI.Manager.AddScreen(actions);
                    UI.Manager.Draw(id, render);
                }
            }

            Thread.Sleep(16);
        }
        UI.Manager.Destroy();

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
