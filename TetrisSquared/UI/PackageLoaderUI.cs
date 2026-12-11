namespace TetrisSquared.UI;
using Picker = Pickers;
using System.Diagnostics;
using System.Runtime.InteropServices;
class PackageLoaderUI
{
    private static List<string> pluginDirectories = new List<string>();
    public static void Interractive()
    {
        InitializePlugins();
        Console.WriteLine("do you wish to filter the loaded packages? (yes/no)");
        Console.WriteLine("you can change or add plugin directories by typing 'dir'");
        bool hasFilter = false;
        while (true)
        {
            string response = UserPick(new string[] { "Yes", "No", "Dir" });
            if ("Yes".Equals(response))
            {
                hasFilter = true;
                FilterInteractive();
            }
            else if ("No".Equals(response))
            {
                return;
            }
            else if ("Dir".Equals(response))
            {
                if (hasFilter)
                {
                    Console.WriteLine("You have already applied a filter. Modifying directories will reset the filters, confirm action with 'yes'.");
                }
                if (!hasFilter || "Yes".Equals(UserPick(["Yes", "No"])))
                    DirInteractive();
                else
                    Console.WriteLine("Directory modification cancelled.");
            }
            else
            {
                Console.WriteLine($"Error: invalid response, {response}");
            }
        }
    }

    internal static string ResolvePluginDirectory(string baseDirectory)
    {
        var output = new DirectoryInfo(Path.GetFullPath(baseDirectory));
        if (!output.Exists)
            throw new DirectoryNotFoundException($"Application output directory '{output.FullName}' does not exist.");

        // Project output sits below <repository>/<project>/bin; include sibling plugin projects.
        for (DirectoryInfo? directory = output.Parent; directory != null; directory = directory.Parent)
        {
            if (directory is { Name: "bin", Parent.Parent: { } repository })
                return repository.FullName;
        }

        return output.FullName;
    }

    private enum FilterTargets
    {
        Blocks,
        Pieces,
        UIs,
        Managers
    }
    private enum FilterSettings
    {
        Namespaces,
        Groups
    }
    private static void FilterInteractive()
    {
        Console.WriteLine("what do you wish to filter? (blocks/pieces/uis/managers)");

        FilterTargets target = FilterTargets.Blocks;
        while(true){
            string response = Console.ReadLine() ?? "";
            if ("blocks".Equals(response.Trim().ToLower()) || "block".Equals(response.Trim().ToLower()) || "b".Equals(response.Trim().ToLower()))
            {
                target = FilterTargets.Blocks;
                break;
            }
            else if ("pieces".Equals(response.Trim().ToLower()) || "piece".Equals(response.Trim().ToLower()) || "p".Equals(response.Trim().ToLower()))
            {
                target = FilterTargets.Pieces;
                break;
            }
            else if ("uis".Equals(response.Trim().ToLower()) || "ui".Equals(response.Trim().ToLower()) || "u".Equals(response.Trim().ToLower()))
            {
                target = FilterTargets.UIs;
                break;
            }
            else if (new[] { "manager", "managers", "screenmanager", "screenmanagers", "m" }.Contains(response.Trim().ToLower()))
            {
                target = FilterTargets.Managers;
                break;
            }
            else
            {
                Console.WriteLine("Please answer 'blocks', 'pieces', 'uis' or 'managers'.");
            }
        }
        Console.WriteLine($"do you wish to filter by groups for namespaces (came together) or groups (designed together)?");
        FilterSettings setting = FilterSettings.Namespaces;
        while (true)
        {
            string groupResponse = Console.ReadLine() ?? "";
            if ("namespaces".Equals(groupResponse.Trim().ToLower()) || "namespace".Equals(groupResponse.Trim().ToLower()) || "n".Equals(groupResponse.Trim().ToLower()))
            {
                setting = FilterSettings.Namespaces;
                break;
            }
            else if ("groups".Equals(groupResponse.Trim().ToLower()) || "group".Equals(groupResponse.Trim().ToLower()) || "g".Equals(groupResponse.Trim().ToLower()))
            {
                setting = FilterSettings.Groups;
                break;
            }
            else
            {
                Console.WriteLine("Please answer 'namespaces' or 'groups'.");
            }
        }
        Console.WriteLine($"Filtering {target} by {setting}");
        Dictionary<string, HashSet<string>> possibilities = [];
        switch (target)
        {
            case FilterTargets.Blocks:
                if (setting == FilterSettings.Namespaces)
                {
                    possibilities = Picker.Block.GetNamespaces(false);
                }
                else if (setting == FilterSettings.Groups)
                {
                    possibilities = Picker.Block.GetGroupNames(false);
                }
                break;
            case FilterTargets.Pieces:
                if (setting == FilterSettings.Namespaces)
                {
                    possibilities = Picker.Piece.GetNamespaces(false);
                }
                else if (setting == FilterSettings.Groups)
                {
                    possibilities = Picker.Piece.GetGroupNames(false);
                }
                break;
            case FilterTargets.UIs:
                if (setting == FilterSettings.Namespaces)
                {
                    possibilities = Picker.UI.GetNamespaces(false);
                }
                else if (setting == FilterSettings.Groups)
                {
                    possibilities = Picker.UI.GetGroupNames(false);
                }
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        Console.WriteLine("available entries:");
        string[] keys = possibilities.Keys.ToArray();
        for (int i = 0; i < keys.Length; i++)
        {
            var key = keys[i];
            Console.WriteLine($"({i}) {key}: {string.Join(", ", possibilities[key])}");
        }
        Console.WriteLine("Select an entry by its number:");
        int selectedIndex;
        while (true)
        {
            if (keys.Length == 0)
            {
                Console.WriteLine("No available entries to select.");
                return;
            }
            string input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out selectedIndex) && selectedIndex >= 0 && selectedIndex < keys.Length)
            {
                break;
            }
            Console.WriteLine("Invalid selection. Please enter a valid number between 0 and " + (keys.Length - 1) + ":");
        }
        string filterValue = possibilities.Keys.ElementAt(selectedIndex);
        switch (target)
        {
            case FilterTargets.Blocks:
                Picker.Block.LoadFromFilter(false, filterValue);
                break;
            case FilterTargets.Pieces:
                Picker.Piece.LoadFromFilter(false, setting == FilterSettings.Namespaces ? filterValue : null, setting == FilterSettings.Groups ? filterValue : null);
                break;
            case FilterTargets.UIs:
                Picker.UI.LoadFromFilter(false, setting == FilterSettings.Namespaces ? filterValue : null, setting == FilterSettings.Groups ? filterValue : null);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
    private static void InitializePlugins()
    {
        if (pluginDirectories.Count == 0)
        {
            pluginDirectories.Add(ResolvePluginDirectory(AppContext.BaseDirectory));
        }
        Console.WriteLine("getting plugins from:");
        foreach ((string path, int i) in pluginDirectories.Select((path, i) => (path, i)))
        {
            Console.WriteLine($"\t{i}: {path}");
        }
        Console.WriteLine("starting Package Loaders...");
        bool first = true;
        foreach ((string path, int i) in pluginDirectories.Select((path, i) => (path, i)))
        {
            Console.Write($"initializing dir: {i}/{pluginDirectories.Count}\r");
            Picker.Block.Init(path, first, !first);
            Picker.Piece.Init(path, first, !first);
            Picker.UI.Init(path, first, !first);
            first = false;
        }
        Console.WriteLine("Package Loaders Initialized.");
        Console.WriteLine($"Found {Picker.Block.Count()} Blocks.");
        Console.WriteLine($"Found {Picker.Piece.Count()} Pieces.");
        Console.WriteLine($"Found {Picker.UI.Count()} UIs.");
        Console.WriteLine("Package Loader ready.");
    }
    private static string UserPick(string[] options)
    {
        while (true)
        {
            Console.WriteLine("Please choose an option:");
            for (int i = 0; i < options.Length; i++)
            {
                Console.WriteLine($"\t{i + 1}: {options[i]}");
            }
            Console.Write("> ");
            string input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= options.Length)
            {
                return options[choice - 1];
            }
            foreach (string option in options)
            {
                if (option.ToLower().Trim() == input.ToLower().Trim())
                {
                    return option;
                }
            }
            Console.WriteLine("Invalid choice, please try again.");
        }
    }
    private static void DirInteractive()
    {
        Console.WriteLine("Do you want to empty the current plugin directories?");
        foreach ((string path, int i) in pluginDirectories.Select((path, i) => (path, i)))
        {
            Console.WriteLine($"\t{path}");
        }
        string input = UserPick([ "Yes", "No" ]);
        if (input == "Yes")
        {
            pluginDirectories.Clear();
            Console.WriteLine("Plugin directories emptied.");
        }
        input = "";
        while (true)
        {
            Console.WriteLine("Current plugin directories:");
            foreach ((string path, int i) in pluginDirectories.Select((path, i) => (path, i)))
            {
                Console.WriteLine($"\t{i}: {path}");
            }
            if (pluginDirectories.Count != 0)
            {
                Console.WriteLine("Do you want to add a new plugin directory?");
                input = UserPick([ "Yes", "No" , "Restart"]);
            }
            if (pluginDirectories.Count == 0 || input == "Yes")
            {
                string? newDir = FilePicker.ChooseFile();
                if (!string.IsNullOrWhiteSpace(newDir))
                {
                    pluginDirectories.Add(newDir);
                    Console.WriteLine($"Added plugin directory: {newDir}");
                }
            }
            else if (input == "Restart")
            {
                pluginDirectories.Clear();
                Console.WriteLine("Plugin directories emptied.");
            }
        }

    }
}

// copied from the github repository: "https://github.com/dendersen/assemblySimulator.git"
// file link: https://github.com/dendersen/assemblySimulator/blob/master/assemblySimulator/FilePicker.cs
// code is taken from the assemblySimulator repository, this repository is by s235777 (student in this group)
// the code has been delivered and graded as a part of a project for the class 02155

// slight modifications have been made
public static class FilePicker 
{
    public static string? ChooseFile(string title = "Select a directory with plugins")
    {
        Console.WriteLine(title);
        string? filePath = null;
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            filePath = PickFileWindows();
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            filePath = PickFileLinux(title);
        }
        if (string.IsNullOrWhiteSpace(filePath))
        {
            Console.Error.WriteLine("Failed to pick a file with GUI");
            Console.WriteLine("type '!' to fail gracefully, or enter a file path manually.");
            while (string.IsNullOrWhiteSpace(filePath))
            {
                Console.WriteLine("File path: ");
                filePath = Console.ReadLine();
            }
            return string.Equals("!", filePath) ? null : filePath;
        }
        return filePath;
    }

    private static string? PickFileWindows()
    {
        // powershell
        var psScript = "[System.Reflection.Assembly]::LoadWithPartialName('System.windows.forms') | Out-Null; ";
        psScript += "$dialog = New-Object System.Windows.Forms.FolderBrowserDialog; " +
                    "if ($dialog.ShowDialog() -eq [System.Windows.Forms.DialogResult]::OK) { Write-Output $dialog.SelectedPath }";

        return RunCommand("powershell", $"-NoProfile -Command \"{psScript}\"");
    }

    private static string? PickFileLinux(string title)
    {
        string? result;

        { // gnome zenity
            string zenityArgs = $"--file-selection --title=\"{title}\"";
            zenityArgs += " --directory";
            result = RunCommand("zenity", zenityArgs);
        }

        if (string.IsNullOrWhiteSpace(result))
        {// kde kdialog
            string kdialogArgs = $"--title=\"{title}\"";
            kdialogArgs += " --getexistingdirectory .";
            result = RunCommand("kdialog", kdialogArgs);
        }
        return result;
    }

    private static string? RunCommand(string command, string args)
    {
        try
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = command,
                    Arguments = args,
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            string output = process.StandardOutput.ReadToEnd().Trim();
            process.WaitForExit();

            return string.IsNullOrEmpty(output) ? null : output;
        }
        catch
        {
            // Command tool was not found on the system
            return null;
        }
    }
}
