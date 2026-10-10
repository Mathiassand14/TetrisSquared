using System.Runtime.InteropServices;

namespace TetrisSquared.Tetris;

[StructLayout(LayoutKind.Explicit, Size = 4)]
public struct Vector2
{
    public Vector2(UInt16 x, UInt16 y)
    {
        X = x;
        Y = y;
    }
    
    public Vector2(UInt32 xy)
    {
        XY = xy;
    }
    

    [FieldOffset(0)]
    public UInt32 XY;
    
    
    /// <summary>
    /// The x-coordinate of the vector.
    /// </summary>
    [FieldOffset(0)]
    public UInt16 X;
    
    /// <summary>
    /// The y-coordinate of the vector.
    /// </summary>
    [FieldOffset(2)]
    public UInt16 Y;
    
    
    
    
}