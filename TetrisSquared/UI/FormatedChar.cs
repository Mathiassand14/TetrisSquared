namespace TetrisSquared.UI;

public struct FormatedChar
{
    public char Character;
    public byte[] forgroundColor;
    public byte[] backgroundColor;
    public static readonly string AnsiForeground = "\x1b[38;2;<R>;<G>;<B>m";
    public static readonly string AnsiBackground = "\x1b[48;2;<R>;<G>;<B>m";
    public static readonly string AnsiReset = "\x1b[0m";
    public static readonly byte[] White = [255, 255, 255];
    public static readonly byte[] Black = [0, 0, 0];
    public static readonly byte[] Red = [255, 0, 0];
    public static readonly byte[] Green = [0, 255, 0];
    public static readonly byte[] Blue = [0, 0, 255];
    public static readonly byte[] Yellow = [255, 255, 0];
    public static readonly byte[] Cyan = [0, 255, 255];
    public static readonly byte[] Magenta = [255, 0, 255];
    public static byte[] RandomColor => [(byte)Random.Shared.Next(0, 256), (byte)Random.Shared.Next(0, 256), (byte)Random.Shared.Next(0, 256)];
    public static byte[][] GetRandomStrongColors()
    {
        byte[][] Colors = [
            White,
            Black,
            Red,
            Green,
            Blue,
            Yellow,
            Cyan,
            Magenta
        ];
        Random.Shared.Shuffle(Colors);
        return Colors;
    }
    public FormatedChar(char character, byte[] foreGroundColor, byte[] backGroundColor)
    {
        if (foreGroundColor.Length != 3)
            throw new ArgumentException("Foreground color must have 3 elements (RGB).");
        if (backGroundColor.Length != 3)
            throw new ArgumentException("Background color must have 3 elements (RGB).");
        forgroundColor = foreGroundColor;
        backgroundColor = backGroundColor;
        Character = character;
    }
    public static string ForegroundAnsi(FormatedChar fc)
    {
        if (fc.forgroundColor == null || fc.forgroundColor.Length != 3)
            throw new ArgumentException("Foreground color must have 3 elements (RGB).");
        return AnsiForeground
            .Replace("<R>", fc.forgroundColor[0].ToString())
            .Replace("<G>", fc.forgroundColor[1].ToString())
            .Replace("<B>", fc.forgroundColor[2].ToString());
    }
    public static string BackgroundAnsi(FormatedChar fc)
    {
        if (fc.backgroundColor == null || fc.backgroundColor.Length != 3)
            throw new ArgumentException("Background color must have 3 elements (RGB).");
        return AnsiBackground
            .Replace("<R>", fc.backgroundColor[0].ToString())
            .Replace("<G>", fc.backgroundColor[1].ToString())
            .Replace("<B>", fc.backgroundColor[2].ToString());
    }
    public static string AnsiFormatted(FormatedChar fc)
    {
        return $"{ForegroundAnsi(fc)}{BackgroundAnsi(fc)}{fc.Character}";
    }
    public static string AnsiFormatted_R(FormatedChar fc)
    {
        return $"{AnsiFormatted(fc)}{AnsiReset}";
    }
}