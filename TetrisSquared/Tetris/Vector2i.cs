using System.Runtime.InteropServices;

namespace TetrisSquared.Tetris;

[StructLayout(LayoutKind.Explicit, Size = 4)]
public record struct Vector2i
{
    public Vector2i(short x, short y)
    {
        X = x;
        Y = y;
    }

    public Vector2i(int x, int y)
    {
        X = checked((short)x);
        Y = checked((short)y);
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
        new(checked((short)(left.X + right.X)), checked((short)(left.Y + right.Y)));

    public static Vector2i operator +(Vector2i left, Vector2u right) =>
        new(checked((short)(left.X + right.X)), checked((short)(left.Y + right.Y)));

    public static Vector2i operator +(Vector2u left, Vector2i right) => right + left;

    public static Vector2i operator +(Vector2i vector, short scalar) =>
        new(checked((short)(vector.X + scalar)), checked((short)(vector.Y + scalar)));

    public static Vector2i operator +(short scalar, Vector2i vector) => vector + scalar;

    public static Vector2i operator +(Vector2i vector, ushort scalar) =>
        new(checked((short)(vector.X + scalar)), checked((short)(vector.Y + scalar)));

    public static Vector2i operator +(ushort scalar, Vector2i vector) => vector + scalar;

    #endregion

    #region Subtraction (-)

    public static Vector2i operator -(Vector2i left, Vector2i right) =>
        new(checked((short)(left.X - right.X)), checked((short)(left.Y - right.Y)));

    public static Vector2i operator -(Vector2i left, Vector2u right) =>
        new(checked((short)(left.X - right.X)), checked((short)(left.Y - right.Y)));

    public static Vector2i operator -(Vector2u left, Vector2i right) =>
        new(checked((short)(left.X - right.X)), checked((short)(left.Y - right.Y)));

    public static Vector2i operator -(Vector2i vector, short scalar) =>
        new(checked((short)(vector.X - scalar)), checked((short)(vector.Y - scalar)));

    public static Vector2i operator -(short scalar, Vector2i vector) =>
        new(checked((short)(scalar - vector.X)), checked((short)(scalar - vector.Y)));

    public static Vector2i operator -(Vector2i vector, ushort scalar) =>
        new(checked((short)(vector.X - scalar)), checked((short)(vector.Y - scalar)));

    public static Vector2i operator -(ushort scalar, Vector2i vector) =>
        new(checked((short)(scalar - vector.X)), checked((short)(scalar - vector.Y)));

    #endregion

    #region Multiplication (*)

    public static Vector2i operator *(Vector2i left, Vector2i right) =>
        new(checked((short)(left.X * right.X)), checked((short)(left.Y * right.Y)));

    public static Vector2i operator *(Vector2i vector, short scalar) =>
        new(checked((short)(vector.X * scalar)), checked((short)(vector.Y * scalar)));

    public static Vector2i operator *(short scalar, Vector2i vector) => vector * scalar;

    public static Vector2i operator *(Vector2i vector, ushort scalar) =>
        new(checked((short)(vector.X * scalar)), checked((short)(vector.Y * scalar)));

    public static Vector2i operator *(ushort scalar, Vector2i vector) => vector * scalar;

    #endregion

    #region Division (/)

    public static Vector2i operator /(Vector2i left, Vector2i right) =>
        new(checked((short)(left.X / right.X)), checked((short)(left.Y / right.Y)));

    public static Vector2i operator /(Vector2i vector, short scalar) =>
        new(checked((short)(vector.X / scalar)), checked((short)(vector.Y / scalar)));

    public static Vector2i operator /(Vector2i vector, ushort scalar) =>
        new(checked((short)(vector.X / scalar)), checked((short)(vector.Y / scalar)));

    #endregion

    #region Remainder (%)

    public static Vector2i operator %(Vector2i left, Vector2i right) =>
        new(checked((short)(left.X % right.X)), checked((short)(left.Y % right.Y)));

    public static Vector2i operator %(Vector2i vector, short scalar) =>
        new(checked((short)(vector.X % scalar)), checked((short)(vector.Y % scalar)));

    public static Vector2i operator %(Vector2i vector, ushort scalar) =>
        new(checked((short)(vector.X % scalar)), checked((short)(vector.Y % scalar)));

    #endregion
}
