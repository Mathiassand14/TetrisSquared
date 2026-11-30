namespace TetrisSquared;
class Program
{
    internal static readonly Enum[] testt = [Axis.X, test.Y];

    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine(testt[0].GetType());
        Console.WriteLine(testt[1].GetType());
        
        UI.PackageLoaderUI.Interractive();
        Tetris.IBlock? block_0 = Pickers.Block.GetItemInstance() ?? throw new InvalidOperationException("Failed to get a block instance.");
        Tetris.IBlock? block_1 = Pickers.Block.GetItemInstance() ?? throw new InvalidOperationException("Failed to get a block instance.");
        Tetris.IBlock? block_2 = Pickers.Block.GetItemInstance() ?? throw new InvalidOperationException("Failed to get a block instance.");
        Tetris.IBlock? block_3 = Pickers.Block.GetItemInstance() ?? throw new InvalidOperationException("Failed to get a block instance.");
        int index_0 = UI.Manager.AddScreen();
        int index_1 = UI.Manager.AddScreen();
        int index_2 = UI.Manager.AddScreen();
        int index_3 = UI.Manager.AddScreen();
        UI.Manager.Draw(index_0, block_0, 1, 2);
        UI.Manager.Draw(index_1, block_1, 1, 2);
        UI.Manager.Draw(index_2, block_2, 1, 2);
        UI.Manager.Draw(index_3, block_3, 1, 2);
        Console.WriteLine("Press any enter to exit...");
        Console.ReadLine();
    }
}



internal enum Axis
{
    X = 1,
    Y = 0
}

internal enum test
{
    X = 1,
    Y = 2
}