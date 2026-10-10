namespace TetrisSquared.Pickers;
using static TetrisSquared.Pickers.Handlers.Picker; 
using System.Diagnostics;
internal class Picker_<T>
{
    public static readonly Type targetType = typeof(T);
    protected static Type[]? loadedTypes;
    protected static Type[]? availableTypes;
    public static void Init(string? path = null, bool replaceTypes = false, bool appendTypes = false)
    {
        Update(targetType, ref availableTypes, replaceTypes, appendTypes, path);
    }
    public static Type Get(int index = -1)
    {
        if (loadedTypes == null || loadedTypes.Length == 0)
            return PickType(targetType, ref availableTypes, index);
        
        return PickType(targetType, ref loadedTypes, index);
    }
    public static int Count()
    {
        if (loadedTypes == null || loadedTypes.Length == 0)
            return availableTypes?.Length ?? 0;
        
        return loadedTypes?.Length ?? 0;
    }
    public static Dictionary<string, HashSet<string>> GetNamespaces(bool onlyLoaded)
    {
        Dictionary<string, HashSet<string>> namespaces = [];
        foreach (Type t in onlyLoaded ? (loadedTypes ?? []) : (availableTypes ?? []))
        {
            string nameSpace = t.Namespace ?? "<Unknown>";
            if (!namespaces.TryGetValue(nameSpace, out var value))
            {
                namespaces.Add(nameSpace, [t.FullName ?? t.Name]);
            }
            else
            {
                value.Add(t.FullName ?? t.Name);
            }
        }
        return namespaces;
    }
    public static Dictionary<string, HashSet<string>> GetGroupNames(bool onlyLoaded){
        Dictionary<string, HashSet<string>> groups = [];
        foreach (Type t in onlyLoaded ? (loadedTypes ?? []) : (availableTypes ?? []))
        {
            string group = GetGroupName(t) ?? "None";
            if (!groups.TryGetValue(group, out var value))
            {
                groups.Add(group, [t.FullName ?? t.Name]);
            }
            else
            {
                value.Add(t.FullName ?? t.Name);
            }
        }
        return groups;
    }
    private static string? GetGroupName(Type t)
    {
        return LoadStaticValue<string>(t, "GroupName");
    }
    /// <summary>
    /// Filters the available types based on the specified namespace and group name, null to ignore a filter.
    /// </summary>
    /// <param name="replaceLoaded">Whether to replace the currently loaded types with the filtered types.</param>
    /// <param name="nameSpace">The namespace to filter by.</param>
    /// <param name="GroupName">The group name to filter by.</param>
    /// <returns>True if any types matched the filter and were loaded; false otherwise.</returns>
    public static bool LoadFromFilter(bool replaceLoaded, string? nameSpace = null, string? GroupName = null)
    {
        List<Type> filterdTypes = [];
        
        foreach (Type t in availableTypes ?? [])
        {
            if (nameSpace != null && !nameSpace.Equals(t.Namespace))
            {
                Debug.WriteLine($"TypeFilter {{{t.Name}}}: Namespace {t.Namespace} not {nameSpace}");
                continue;
            }
            if (GroupName != null && !GroupName.Equals(GetGroupName(t)))
            {
                Debug.WriteLine($"TypeFilter {{{t.Name}}}: group name {GetGroupName(t)} not {GroupName}");
                continue;
            }
            filterdTypes.Add(t);
        }
        if (filterdTypes.Count == 0)
            return false;
        
        if (replaceLoaded)
            loadedTypes = filterdTypes.ToArray();
        else
            loadedTypes = (loadedTypes ?? []).Concat(filterdTypes).ToArray();
        return true;
    }
}