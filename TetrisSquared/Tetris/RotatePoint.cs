namespace TetrisSquared.Tetris;

public struct RotatePoint
{
    private Vector2i _point;

    /// <summary>Creates the nearest valid rotation point to the center of the given grid size.</summary>
    /// <remarks>Each dimension must be 1–32768. Mixed integer/half-integer centers use the lower integer point.</remarks>
    public RotatePoint(Vector2u size)
    {
        
        if (size.X == 0 || size.Y == 0)
            throw new ArgumentOutOfRangeException(nameof(size), size,
                "Each dimension must be over 1");

        float x = (size.X - 1) / 2f;
        float y = (size.Y - 1) / 2f;
        Position = size.X % 2 == size.Y % 2 ? (x, y) : (MathF.Floor(x), MathF.Floor(y));
    }

    public RotatePoint(float x, float y)
    {
        Position = (x, y);
    }

    public RotatePoint((float x, float y) point) 
    {
        Position = point;
    }


    public RotatePoint(Vector2i point)
    {
        Position = (point.X, point.Y);
    }

    public readonly float X => _point.X / 2f;

    public readonly float Y => _point.Y / 2f;

    public (float x, float y) Position
    {
        get => (X, Y);

        set
        {
            CheckValues(value.x, value.y);
            _point.X = (short)(value.x * 2);
            _point.Y = (short)(value.y * 2);
        }
    }
    

    public readonly bool OnBlock => X % 1 != 0.5;

    public static RotatePoint operator * (RotatePoint rotatePoint, ushort scalar)
    {
        return new RotatePoint(rotatePoint._point *  scalar);
    }

    private static void CheckValues(float x, float y)
    {
        CheckValue(x, nameof(x));
        CheckValue(y, nameof(y));

        bool sameType = Math.Abs((int)(x * 2) % 2) == Math.Abs((int)(y * 2) % 2);
        if (!sameType)
            throw new ArgumentException("x and y must both be whole numbers or both be halves (e.g. 1 and 3, or 1.5 and 2.5).");
    }

    private static void CheckValue(float value, string parameterName)
    {
        if (value % 0.5f != 0f)
            throw new ArgumentOutOfRangeException(parameterName, value, "Value must be a multiple of 0.5.");
    }
}
