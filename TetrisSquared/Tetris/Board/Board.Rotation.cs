using System;
using System.Collections.Generic;

namespace TetrisSquared.Tetris;

public sealed partial class Board
{
    private Rotation _rotation;

    internal Rotation Rotation
    {
        get => _rotation;
        set => _rotation = (Rotation)(((int)value % 4 + 4) % 4);
    }

    private IEnumerable<Vector2i> RotationOffsets()
    {
        yield return new Vector2i(0, 0);
        for (int attempt = 0; attempt < ChunkSize; attempt++)
        {
            int distance = attempt == 0 ? ChunkSize : attempt;
            foreach (Vector2i offset in SquareRingOffsets(distance))
                yield return offset;
        }
    }

    private static IEnumerable<Vector2i> SquareRingOffsets(int distance)
    {
        yield return new Vector2i(0, distance);
        yield return new Vector2i(0, -distance);
        yield return new Vector2i(distance, 0);
        yield return new Vector2i(-distance, 0);

        for (int offset = -distance; offset < distance; offset++)
        {
            if (offset == 0) continue;
            yield return new Vector2i(offset, distance);
            yield return new Vector2i(-offset, -distance);
            yield return new Vector2i(distance, -offset);
            yield return new Vector2i(-distance, offset);
        }
    }

    private static Dictionary<Rotation, IBlock?[,]> CreateRotations(
        IBlock?[,] source,
        RotatePoint rotationPoint)
    {
        var rotations = new Dictionary<Rotation, IBlock?[,]>(capacity: 4);
        IBlock?[,] current = NormalizeBlocks(source, rotationPoint);

        for (int i = 0; i < 4; i++)
        {
            rotations[(Rotation)i] = current;
            current = RotateBlocks90(current);
        }

        return rotations;
    }

    private static IBlock?[,] NormalizeBlocks(
        IBlock?[,] blocks,
        RotatePoint rotationPoint)
    {
        int width = blocks.GetLength(0);
        int height = blocks.GetLength(1);

        if (width == 0 || height == 0)
            throw new ArgumentException("A piece must have a non-empty shape.", nameof(blocks));

        float pivotX = rotationPoint.X;
        float pivotY = rotationPoint.Y;

        
        float reach = MathF.Max(
            MathF.Max(MathF.Abs(pivotX), MathF.Abs(width - 1 - pivotX)),
            MathF.Max(MathF.Abs(pivotY), MathF.Abs(height - 1 - pivotY)));

        bool halfIntegerPivot = pivotX != MathF.Truncate(pivotX);
        float center = halfIntegerPivot
            ? MathF.Ceiling(reach - 0.5f) + 0.5f
            : MathF.Ceiling(reach);

        int size = checked((int)(2 * center + 1));
        int offsetX = checked((int)(center - pivotX));
        int offsetY = checked((int)(center - pivotY));

        var normalized = new IBlock?[size, size];

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                normalized[x + offsetX, y + offsetY] = blocks[x, y];

        return normalized;
    }

    private static IBlock?[,] RotateBlocks90(IBlock?[,] blocks)
    {
        int size = blocks.GetLength(0);
        var rotated = new IBlock?[size, size];

        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                rotated[x, y] = blocks[y, size - 1 - x];

        return rotated;
    }
}
