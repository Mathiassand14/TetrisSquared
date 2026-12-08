using System.Drawing;

namespace TetrisSquared.UI;

public static class ColorExtensions
{

    public static byte[] ToRgb(this Color color) => [color.R, color.G, color.B];

    public static int ToHex(this Color color) =>
        (color.R << 16) | (color.G << 8) | color.B;
}
