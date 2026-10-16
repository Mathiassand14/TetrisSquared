using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
namespace TetrisSquared.Tetris;



public abstract class Tetramino : ITetramino
{
    private readonly Dictionary<Rotation, IBlock[,]> _blocks;
    private Rotation _rotation;


    protected Tetramino(IBlock[,] blocks, RotatePoint rotationPoint)
    {
        Rotation = Rotation.Deg0;
        var tempBlocks = NormalizeBlocks(blocks, rotationPoint);
        _blocks = new();

        for (int i = 0; i < 4; i++)
        {
            _blocks[Rotation] = tempBlocks;
            tempBlocks = RotateBlocks90(tempBlocks);
            Rotation++;
        }

        
    }

    public Rotation Rotation
    {
        get => _rotation;
        internal set=> _rotation = (Rotation)(((int)value % 4 + 4) % 4);
    }

    internal void Rotate(RotationDirection direction) => Rotation += (int)direction;

    
    
    public Vector2u Size => new Vector2u(Blocks.GetLength(0), Blocks.GetLength(1));
    
    public IBlock[,] Blocks => _blocks[Rotation];

    public IBlock this[int x, int y] =>  Blocks[x, y];
    
    public IBlock this[Vector2u position] => this[position.X, position.Y];

    private static IBlock[,] NormalizeBlocks(IBlock[,] blocks, RotatePoint rotationPoint)
    {
        int width = blocks.GetLength(0);
        int height = blocks.GetLength(1);
        float rX = rotationPoint.X;
        float rY = rotationPoint.Y;

        // How far the farthest cell is from the rotation point
        float reach = new[] { rX, width - 1 - rX, rY, height - 1 - rY }
            .Select(MathF.Abs)
            .Max();

        int size = (int)(reach * 2) + 1;
        int offsetX = (int)(reach - rX);
        int offsetY = (int)(reach - rY);

        IBlock[,] nBlocks = new IBlock[size, size];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                nBlocks[x + offsetX, y + offsetY] = blocks[x, y];

        return nBlocks;
    }

    private static IBlock[,] RotateBlocks90(IBlock[,] blocks)
    {
        int size = blocks.GetLength(0);
        IBlock[,] rotated = new IBlock[size, size];

        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                rotated[x, y] = blocks[y, size - 1 - x];

        return rotated;
    }
}

