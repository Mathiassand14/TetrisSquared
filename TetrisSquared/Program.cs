namespace TetrisSquared;
class Program
{
    static void Main(string[] args)
    {
        UI.Actions actions = new UI.Actions();
        
        Pickers.UI.Init();
        Pickers.Piece.Init();
        Pickers.Block.Init();

        Tetris.IPiece[] pieces = Pickers.Piece.GetWithRule(); 
        Console.WriteLine("Pieces:");
        foreach (var piece in pieces)
        {
            Console.WriteLine(piece.Name);
        }

        Dictionary<string, Tuple<string[], Type>> OOB_rule = new Dictionary<string, Tuple<string[], Type>>
        {
            { "Type", new Tuple<string[], Type>([Tetris.BlockType.OOB.ToString()], typeof(Tetris.BlockType)) }
        };
        Tetris.IBlock[] OOB = Pickers.Block.GetWithRule(OOB_rule);
        
        Console.WriteLine("OOB blocks:");
        foreach (var b in OOB)
        {
            Console.WriteLine(b.Type);
        }

        Dictionary<string, Tuple<string[], Type>> Empty_rule = new Dictionary<string, Tuple<string[], Type>>
        {
            { "Type", new Tuple<string[], Type>([Tetris.BlockType.Empty.ToString()], typeof(Tetris.BlockType)) }
        };
        Tetris.IBlock[] Empty = Pickers.Block.GetWithRule(Empty_rule);
        Console.WriteLine("Empty blocks:");
        foreach (var b in Empty)
        {
            Console.WriteLine(b.Type);
        }
        
        UI.IUI[] UIs = Pickers.UI.GetWithRule();
        foreach (var ui in UIs)
        {
            Console.WriteLine(ui.Name);
        }
        
        
        Tetris.Board board = new(pieces, pieces[0], 2, Empty[0], OOB[0], 2,1);
        
        Tetris.Render[] r = board.UpdateRenders();
        Console.WriteLine("Renders:");
        foreach (var render in r)
        {
            Console.WriteLine(render);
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
        actions.Quit += () => { quit = false; };
        actions.Save += () => { };
        actions.Load += () => { };
        Dictionary<ushort, Guid> screens = [];
        while (!quit)
        {
            if (pause) { }
            else
            {
                board.Update();
                foreach (Tetris.Render render in board.UpdateRenders())
                {
                    if (!screens.TryGetValue(render.Level, out Guid id))
                        screens[render.Level] = id = UI.Manager.AddScreen(actions);
                    UI.Manager.Draw(id, render);
                }
                Thread.Sleep(16);
            }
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