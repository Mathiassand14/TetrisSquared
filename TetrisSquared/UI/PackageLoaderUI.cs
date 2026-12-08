namespace TetrisSquared.UI;
using Picker = Pickers;

class PackageLoaderUI
{
    public static void Interractive()
    {
        var output = new DirectoryInfo(AppContext.BaseDirectory);

        string path = Path.GetFullPath(Path.Combine(
            output.FullName,
            "..", "..", "..", "..",
            "DLL_Extensions", "bin",
            output.Parent!.Name, // Debug or Release
            output.Name         // net10.0
        ));
        Picker.Block.Init(path);
        Picker.Piece.Init(path);
        Picker.UI.Init(path);
        Picker.ScreenManager.Init(path);

        Console.WriteLine("Package Loaders Initialized.");
        Console.WriteLine($"Found {Picker.Block.Count()} Blocks.");
        Console.WriteLine($"Found {Picker.Piece.Count()} Pieces.");
        Console.WriteLine($"Found {Picker.UI.Count()} UIs.");
        Console.WriteLine($"Found {Picker.ScreenManager.Count()} Managers.");
        Console.WriteLine("Package Loader ready.");

        Console.WriteLine("do you wish to filter the loaded packages? (yes/no)");

        bool finishFilter = false;
        while (!finishFilter)
        {
            string response = Console.ReadLine() ?? "";
            if ("yes".Equals(response.Trim().ToLower()))
            {
                FilterInteractive();
            }
            else if ("no".Equals(response.Trim().ToLower()))
            {
                finishFilter = true;
            }
            else
            {
                Console.WriteLine("Please answer 'yes' or 'no'.");
            }
        }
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
            case FilterTargets.Managers:
                possibilities = setting == FilterSettings.Namespaces
                    ? Picker.ScreenManager.GetNamespaces(false)
                    : Picker.ScreenManager.GetGroupNames(false);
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
            case FilterTargets.Managers:
                Picker.ScreenManager.LoadFromFilter(false, setting == FilterSettings.Namespaces ? filterValue : null, setting == FilterSettings.Groups ? filterValue : null);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
