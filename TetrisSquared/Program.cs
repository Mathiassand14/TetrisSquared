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
        Tetris.Board board = new(pieces, pieces[0], 3, Empty[0], OOB[0], 2);
        
        Tetris.Render[] r = board.UpdateRenders();
        Console.WriteLine("Renders:");
        foreach (var render in r)
        {
            Console.WriteLine(render);
        }

        bool pause = false;
        bool quit = false;

        actions.Down += board.Down;
        actions.Left += board.Left;
        actions.Right += board.Right;
        actions.Hold +=  board.Hold;
        actions.Drop += board.Drop;
        actions.PlaceHere += board.PlaceHere;
        actions.RotateLeft += board.RotateLeft;
        actions.RotateRight += board.RotateRight;
        actions.Pause += () => { pause = !pause; };
        actions.Quit += () => { quit = false; };
        actions.Save += () => { };
        actions.Load += () => { };

        while (!quit)
        {
            
        }

    }
}