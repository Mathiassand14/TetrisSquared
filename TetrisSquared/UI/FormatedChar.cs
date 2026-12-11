namespace TetrisSquared.UI;
using System.Drawing;

public struct FormatedChar
{
    public char Character;
    public Color forgroundColor;
    public Color backgroundColor;
    public static readonly string AnsiForeground = "\x1b[38;2;<R>;<G>;<B>m";
    public static readonly string AnsiBackground = "\x1b[48;2;<R>;<G>;<B>m";
    public static readonly string AnsiReset = "\x1b[0m";
    public static Color RandomColor => Color.FromArgb((byte)Random.Shared.Next(0, 256), (byte)Random.Shared.Next(0, 256), (byte)Random.Shared.Next(0, 256));
    public static Color[] GetRandomStrongColors()
    {
        Color[] Colors = [
            Color.White,
            Color.Black,
            Color.Red,
            Color.Green,
            Color.Blue,
            Color.Yellow,
            Color.Cyan,
            Color.Magenta
        ];
        Random.Shared.Shuffle(Colors);
        return Colors;
    }
    public FormatedChar(char character, Color foreGroundColor, Color backGroundColor)
    {
        forgroundColor = foreGroundColor;
        backgroundColor = backGroundColor;
        Character = character;
    }
    public static string ForegroundAnsi(FormatedChar fc)
    {
        return AnsiForeground
            .Replace("<R>", fc.forgroundColor.R.ToString())
            .Replace("<G>", fc.forgroundColor.G.ToString())
            .Replace("<B>", fc.forgroundColor.B.ToString());
    }
    public static string BackgroundAnsi(FormatedChar fc)
    {
        return AnsiBackground
            .Replace("<R>", fc.backgroundColor.R.ToString())
            .Replace("<G>", fc.backgroundColor.G.ToString())
            .Replace("<B>", fc.backgroundColor.B.ToString());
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