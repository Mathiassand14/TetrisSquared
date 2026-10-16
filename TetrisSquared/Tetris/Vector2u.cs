using System.Runtime.InteropServices;

namespace TetrisSquared.Tetris;

[StructLayout(LayoutKind.Explicit, Size = 4)]
public record struct Vector2u 
{
    public Vector2u(UInt16 x, UInt16 y)
    {
        X = x;
        Y = y;
    }

    public Vector2u(int x, int y)
    {
        X = checked((UInt16)x);
        Y = checked((UInt16)y);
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
        new(checked((UInt16)(left.X + right.X)), checked((UInt16)(left.Y + right.Y)));

    public static Vector2i operator +(Vector2u vector, Int16 scalar) =>
        new(checked((Int16)(vector.X + scalar)), checked((Int16)(vector.Y + scalar)));

    public static Vector2i operator +(Int16 scalar, Vector2u vector) => vector + scalar;

    public static Vector2u operator +(Vector2u vector, UInt16 scalar) =>
        new(checked((UInt16)(vector.X + scalar)), checked((UInt16)(vector.Y + scalar)));

    public static Vector2u operator +(UInt16 scalar, Vector2u vector) => vector + scalar;

    #endregion

    #region Subtraction (-)

    public static Vector2i operator -(Vector2u left, Vector2u right) =>
        new(checked((Int16)(left.X - right.X)), checked((Int16)(left.Y - right.Y)));

    public static Vector2i operator -(Vector2u vector, Int16 scalar) =>
        new(checked((Int16)(vector.X - scalar)), checked((Int16)(vector.Y - scalar)));

    public static Vector2i operator -(Int16 scalar, Vector2u vector) =>
        new(checked((Int16)(scalar - vector.X)), checked((Int16)(scalar - vector.Y)));

    public static Vector2i operator -(Vector2u vector, UInt16 scalar) =>
        new(checked((Int16)(vector.X - scalar)), checked((Int16)(vector.Y - scalar)));

    public static Vector2i operator -(UInt16 scalar, Vector2u vector) =>
        new(checked((Int16)(scalar - vector.X)), checked((Int16)(scalar - vector.Y)));

    #endregion

    #region Multiplication (*)

    public static Vector2u operator *(Vector2u left, Vector2u right) =>
        new(checked((UInt16)(left.X * (UInt32)right.X)),
            checked((UInt16)(left.Y * (UInt32)right.Y)));

    public static Vector2i operator *(Vector2u vector, Int16 scalar) =>
        new(checked((Int16)(vector.X * scalar)), checked((Int16)(vector.Y * scalar)));

    public static Vector2i operator *(Int16 scalar, Vector2u vector) => vector * scalar;

    public static Vector2u operator *(Vector2u vector, UInt16 scalar) =>
        new(checked((UInt16)((UInt32)vector.X * scalar)),
            checked((UInt16)((UInt32)vector.Y * scalar)));

    public static Vector2u operator *(UInt16 scalar, Vector2u vector) => vector * scalar;

    #endregion

    #region Division (/)

    public static Vector2u operator /(Vector2u left, Vector2u right) =>
        new(checked((UInt16)(left.X / right.X)), checked((UInt16)(left.Y / right.Y)));

    public static Vector2i operator /(Vector2u vector, Int16 scalar) =>
        new(checked((Int16)(vector.X / scalar)), checked((Int16)(vector.Y / scalar)));

    public static Vector2u operator /(Vector2u vector, UInt16 scalar) =>
        new(checked((UInt16)(vector.X / scalar)), checked((UInt16)(vector.Y / scalar)));

    #endregion

    #region Remainder (%)

    public static Vector2u operator %(Vector2u left, Vector2u right) =>
        new(checked((UInt16)(left.X % right.X)), checked((UInt16)(left.Y % right.Y)));

    public static Vector2i operator %(Vector2u vector, Int16 scalar) =>
        new(checked((Int16)(vector.X % scalar)), checked((Int16)(vector.Y % scalar)));

    public static Vector2u operator %(Vector2u vector, UInt16 scalar) =>
        new(checked((UInt16)(vector.X % scalar)), checked((UInt16)(vector.Y % scalar)));

    #endregion

    #region Aggergate (Max, Min)

    public static UInt16 Min(Vector2u vector) => Math.Min(vector.X, vector.Y);  
    
    public static UInt16 Max(Vector2u vector) => Math.Max(vector.X, vector.Y);

    #endregion
}
