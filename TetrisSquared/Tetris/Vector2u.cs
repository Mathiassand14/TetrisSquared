using System.Runtime.InteropServices;

namespace TetrisSquared.Tetris;

[StructLayout(LayoutKind.Explicit, Size = 4)]
public record struct Vector2u 
{
    public Vector2u(ushort x, ushort y)
    {
        X = x;
        Y = y;
    }

    public Vector2u(int x, int y)
    {
        X = checked((ushort)x);
        Y = checked((ushort)y);
    }

    public Vector2u(UInt32 xy)
    {
        XY = xy;
    }

    [FieldOffset(0)]
    public UInt32 XY;

    [FieldOffset(0)]
    public UInt16 X;

    [FieldOffset(2)]
    public UInt16 Y;
    

    #region Addition (+)

    public static Vector2u operator +(Vector2u left, Vector2u right) =>
        new(checked((ushort)(left.X + right.X)), checked((ushort)(left.Y + right.Y)));

    public static Vector2i operator +(Vector2u vector, short scalar) =>
        new(checked((short)(vector.X + scalar)), checked((short)(vector.Y + scalar)));

    public static Vector2i operator +(short scalar, Vector2u vector) => vector + scalar;

    public static Vector2u operator +(Vector2u vector, ushort scalar) =>
        new(checked((ushort)(vector.X + scalar)), checked((ushort)(vector.Y + scalar)));

    public static Vector2u operator +(ushort scalar, Vector2u vector) => vector + scalar;

    #endregion

    #region Subtraction (-)

    public static Vector2i operator -(Vector2u left, Vector2u right) =>
        new(checked((short)(left.X - right.X)), checked((short)(left.Y - right.Y)));

    public static Vector2i operator -(Vector2u vector, short scalar) =>
        new(checked((short)(vector.X - scalar)), checked((short)(vector.Y - scalar)));

    public static Vector2i operator -(short scalar, Vector2u vector) =>
        new(checked((short)(scalar - vector.X)), checked((short)(scalar - vector.Y)));

    public static Vector2i operator -(Vector2u vector, ushort scalar) =>
        new(checked((short)(vector.X - scalar)), checked((short)(vector.Y - scalar)));

    public static Vector2i operator -(ushort scalar, Vector2u vector) =>
        new(checked((short)(scalar - vector.X)), checked((short)(scalar - vector.Y)));

    #endregion

    #region Multiplication (*)

    public static Vector2u operator *(Vector2u left, Vector2u right) =>
        new(checked((ushort)(left.X * (UInt32)right.X)),
            checked((ushort)(left.Y * (UInt32)right.Y)));

    public static Vector2i operator *(Vector2u vector, short scalar) =>
        new(checked((short)(vector.X * scalar)), checked((short)(vector.Y * scalar)));

    public static Vector2i operator *(short scalar, Vector2u vector) => vector * scalar;

    public static Vector2u operator *(Vector2u vector, ushort scalar) =>
        new(checked((ushort)((UInt32)vector.X * scalar)),
            checked((ushort)((UInt32)vector.Y * scalar)));

    public static Vector2u operator *(ushort scalar, Vector2u vector) => vector * scalar;

    #endregion

    #region Division (/)

    public static Vector2u operator /(Vector2u left, Vector2u right) =>
        new(checked((ushort)(left.X / right.X)), checked((ushort)(left.Y / right.Y)));

    public static Vector2i operator /(Vector2u vector, short scalar) =>
        new(checked((short)(vector.X / scalar)), checked((short)(vector.Y / scalar)));

    public static Vector2u operator /(Vector2u vector, ushort scalar) =>
        new(checked((ushort)(vector.X / scalar)), checked((ushort)(vector.Y / scalar)));

    #endregion

    #region Remainder (%)

    public static Vector2u operator %(Vector2u left, Vector2u right) =>
        new(checked((ushort)(left.X % right.X)), checked((ushort)(left.Y % right.Y)));

    public static Vector2i operator %(Vector2u vector, short scalar) =>
        new(checked((short)(vector.X % scalar)), checked((short)(vector.Y % scalar)));

    public static Vector2u operator %(Vector2u vector, ushort scalar) =>
        new(checked((ushort)(vector.X % scalar)), checked((ushort)(vector.Y % scalar)));

    #endregion

    #region Aggergate (Max, Min)

    public static ushort Min(Vector2u vector) => Math.Min(vector.X, vector.Y);  
    
    public static ushort Max(Vector2u vector) => Math.Max(vector.X, vector.Y);

    #endregion
}
