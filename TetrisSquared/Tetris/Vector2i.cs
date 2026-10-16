using System.Runtime.InteropServices;

namespace TetrisSquared.Tetris;

[StructLayout(LayoutKind.Explicit, Size = 4)]
public record struct Vector2i
{
    public Vector2i(Int16 x, Int16 y)
    {
        X = x;
        Y = y;
    }

    public Vector2i(int x, int y)
    {
        X = checked((Int16)x);
        Y = checked((Int16)y);
    }
    
    public Vector2i(UInt32 xy)
    {
        XY = xy;
    }

    [FieldOffset(0)]
    public UInt32 XY;

    [FieldOffset(0)]
    public Int16 X;

    [FieldOffset(2)]
    public Int16 Y;
    

    #region Addition (+)

    public static Vector2i operator +(Vector2i left, Vector2i right) =>
        new(checked((Int16)(left.X + right.X)), checked((Int16)(left.Y + right.Y)));

    public static Vector2i operator +(Vector2i left, Vector2u right) =>
        new(checked((Int16)(left.X + right.X)), checked((Int16)(left.Y + right.Y)));

    public static Vector2i operator +(Vector2u left, Vector2i right) => right + left;

    public static Vector2i operator +(Vector2i vector, Int16 scalar) =>
        new(checked((Int16)(vector.X + scalar)), checked((Int16)(vector.Y + scalar)));

    public static Vector2i operator +(Int16 scalar, Vector2i vector) => vector + scalar;

    public static Vector2i operator +(Vector2i vector, UInt16 scalar) =>
        new(checked((Int16)(vector.X + scalar)), checked((Int16)(vector.Y + scalar)));

    public static Vector2i operator +(UInt16 scalar, Vector2i vector) => vector + scalar;

    #endregion

    #region Subtraction (-)

    public static Vector2i operator -(Vector2i left, Vector2i right) =>
        new(checked((Int16)(left.X - right.X)), checked((Int16)(left.Y - right.Y)));

    public static Vector2i operator -(Vector2i left, Vector2u right) =>
        new(checked((Int16)(left.X - right.X)), checked((Int16)(left.Y - right.Y)));

    public static Vector2i operator -(Vector2u left, Vector2i right) =>
        new(checked((Int16)(left.X - right.X)), checked((Int16)(left.Y - right.Y)));

    public static Vector2i operator -(Vector2i vector, Int16 scalar) =>
        new(checked((Int16)(vector.X - scalar)), checked((Int16)(vector.Y - scalar)));

    public static Vector2i operator -(Int16 scalar, Vector2i vector) =>
        new(checked((Int16)(scalar - vector.X)), checked((Int16)(scalar - vector.Y)));

    public static Vector2i operator -(Vector2i vector, UInt16 scalar) =>
        new(checked((Int16)(vector.X - scalar)), checked((Int16)(vector.Y - scalar)));

    public static Vector2i operator -(UInt16 scalar, Vector2i vector) =>
        new(checked((Int16)(scalar - vector.X)), checked((Int16)(scalar - vector.Y)));

    #endregion

    #region Multiplication (*)

    public static Vector2i operator *(Vector2i left, Vector2i right) =>
        new(checked((Int16)(left.X * right.X)), checked((Int16)(left.Y * right.Y)));

    public static Vector2i operator *(Vector2i vector, Int16 scalar) =>
        new(checked((Int16)(vector.X * scalar)), checked((Int16)(vector.Y * scalar)));

    public static Vector2i operator *(Int16 scalar, Vector2i vector) => vector * scalar;

    public static Vector2i operator *(Vector2i vector, UInt16 scalar) =>
        new(checked((Int16)(vector.X * scalar)), checked((Int16)(vector.Y * scalar)));

    public static Vector2i operator *(UInt16 scalar, Vector2i vector) => vector * scalar;

    #endregion

    #region Division (/)

    public static Vector2i operator /(Vector2i left, Vector2i right) =>
        new(checked((Int16)(left.X / right.X)), checked((Int16)(left.Y / right.Y)));

    public static Vector2i operator /(Vector2i vector, Int16 scalar) =>
        new(checked((Int16)(vector.X / scalar)), checked((Int16)(vector.Y / scalar)));

    public static Vector2i operator /(Vector2i vector, UInt16 scalar) =>
        new(checked((Int16)(vector.X / scalar)), checked((Int16)(vector.Y / scalar)));

    #endregion

    #region Remainder (%)

    public static Vector2i operator %(Vector2i left, Vector2i right) =>
        new(checked((Int16)(left.X % right.X)), checked((Int16)(left.Y % right.Y)));

    public static Vector2i operator %(Vector2i vector, Int16 scalar) =>
        new(checked((Int16)(vector.X % scalar)), checked((Int16)(vector.Y % scalar)));

    public static Vector2i operator %(Vector2i vector, UInt16 scalar) =>
        new(checked((Int16)(vector.X % scalar)), checked((Int16)(vector.Y % scalar)));

    #endregion
}
