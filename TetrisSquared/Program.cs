namespace TetrisSquared;

class Program
{
    internal static readonly Enum[] testt = [Axis.X, test.Y];
     

    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine(testt[0].GetType());
        Console.WriteLine(testt[1].GetType());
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