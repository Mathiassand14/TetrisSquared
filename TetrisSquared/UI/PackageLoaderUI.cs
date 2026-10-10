namespace TetrisSquared.UI;
using TetrisSquared.Pickers;
class PackageLoaderUI
{
    public static void Interractive()
    {
        Block.Init();
        Piece.Init();
        UI.Init();

        Console.WriteLine("Package Loaders Initialized.");
        Console.WriteLine($"Found {Block.Count()} Blocks.");
        Console.WriteLine($"Found {Piece.Count()} Pieces.");
        Console.WriteLine($"Found {UI.Count()} UIs.");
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
        UIs
    }
    private enum FilterSettings
    {
        Namespaces,
        Groups
    }
    private static void FilterInteractive()
    {
        Console.WriteLine("what do you wish to filter? (blocks/pieces/uis)");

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
            else
            {
                Console.WriteLine("Please answer 'blocks', 'pieces' or 'uis'.");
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
                    possibilities = Block.GetNamespaces(false);
                }
                else if (setting == FilterSettings.Groups)
                {
                    possibilities = Block.GetGroupNames(false);
                }
                break;
            case FilterTargets.Pieces:
                if (setting == FilterSettings.Namespaces)
                {
                    possibilities = Piece.GetNamespaces(false);
                }
                else if (setting == FilterSettings.Groups)
                {
                    possibilities = Piece.GetGroupNames(false);
                }
                break;
            case FilterTargets.UIs:
                if (setting == FilterSettings.Namespaces)
                {
                    possibilities = UI.GetNamespaces(false);
                }
                else if (setting == FilterSettings.Groups)
                {
                    possibilities = UI.GetGroupNames(false);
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
            string input = Console.ReadLine();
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
                Block.LoadFromFilter(false, filterValue);
                break;
            case FilterTargets.Pieces:
                Piece.LoadFromFilter(false, setting == FilterSettings.Namespaces ? filterValue : null, setting == FilterSettings.Groups ? filterValue : null);
                break;
            case FilterTargets.UIs:
                UI.LoadFromFilter(false, setting == FilterSettings.Namespaces ? filterValue : null, setting == FilterSettings.Groups ? filterValue : null);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}