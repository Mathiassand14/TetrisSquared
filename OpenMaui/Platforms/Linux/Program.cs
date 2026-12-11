using Microsoft.Maui.Platform.Linux;

namespace OpenMaui;

public class Program
{
    public static void Main(string[] args)
    {
        using GUI.GuiConnection? connection = GUI.GuiConnection.FromArguments(args);
        using var app = MauiProgram.CreateMauiApp(connection);
        LinuxApplication.Run(app, connection is null ? args : []);
    }
}
