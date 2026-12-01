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
        Guid screenId_0 = UI.Manager.AddScreen();
        Guid screenId_1 = UI.Manager.AddScreen();
        Guid screenId_2 = UI.Manager.AddScreen();
        Guid screenId_3 = UI.Manager.AddScreen();
        UI.Manager.Draw(screenId_0, block_0, 1, 2);
        UI.Manager.Draw(screenId_1, block_1, 1, 2);
        UI.Manager.Draw(screenId_2, block_2, 1, 2);
        UI.Manager.Draw(screenId_3, block_3, 1, 2);
        Console.WriteLine("Press enter to exit...");
        while (true)
        {
            string input = UI.Manager.Input.ReadLine() ?? throw new InvalidOperationException("Failed to read input.");
            if (input == "exit" || input == "quit" || input == "q" || string.IsNullOrWhiteSpace(input))
            {
                break;
            }
            else
            {
                Console.WriteLine(input);
            }
        }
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