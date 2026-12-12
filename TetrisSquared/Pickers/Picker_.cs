namespace TetrisSquared.Pickers;
using static TetrisSquared.Pickers.Handlers.Picker; 
using System.Diagnostics;
public class Picker_<T>
{
    public static readonly Type targetType = typeof(T);
    protected static Type[]? loadedTypes;
    protected static Type[]? availableTypes;
    protected static Type[] currentTypes => loadedTypes ?? availableTypes ?? [];
    public static void Init(string? path = null, bool replaceTypes = false, bool appendTypes = false)
    {
        Update(targetType, ref availableTypes, replaceTypes, appendTypes, path);
    }
    public static Type Get(int index = -1)
    {
        return PickType(targetType, currentTypes, index);
    }
    public static int Count()
    {
        return currentTypes.Length;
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
            if (GroupName != null && !GroupName.Equals(GetGroupName(t) ?? "None"))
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
            loadedTypes = (loadedTypes ?? []).Concat(filterdTypes).Distinct().ToArray();
        return true;
    }
    public static T? GetItemInstance(int index = -1)
    {
        Type[] types = currentTypes;
        if (types.Length == 0)
            return default;
        if (index == -1)
            index = new Random().Next(0, types.Length);
        else if (index < 0 || index >= types.Length)
            return default;
        
        Type? t = types[index];
        if (t == null)
            return default;
        return (T?) Activator.CreateInstance(t);
    }
    public static bool CheckInstanceRules(T instance, Dictionary<string, Tuple<string[], Type>>? instanceRules = null)
    {
        if (instance == null)
            return false;
        if (instanceRules == null)
            return true;
        foreach ((string key, (string[] accepted, Type type)) in instanceRules)
        {
            string[] values = accepted;
            Object? instanceValue = instance.GetType().GetProperty(key)?.GetValue(instance) ?? null;
            if (instanceValue == null)
                return false;
            if (instanceValue.GetType() != type)
                return false;
            if (!values.Contains(Convert.ChangeType(instanceValue, type).ToString()))
                return false;
        }
        return true;
    }
    public static T[] GetWithRule(Dictionary<string, Tuple<string[], Type>>? instanceRules = null, Dictionary<string, Tuple<string[], Type>>? staticRules = null )
    {
        static bool CheckStaticRules(Type t, Dictionary<string, Tuple<string[], Type>>? staticRules)
        {
            if (staticRules == null)
                return true;
            foreach ((string key, (string[] accepted, Type type)) in staticRules)
            {
                string[] values = accepted;
                Object? staticValue = t.GetProperty(key)?.GetValue(null) ?? null;
                if (staticValue == null)
                    return false;
                if (staticValue.GetType() != type)
                    return false;
                if (!values.Contains(Convert.ChangeType(staticValue, type).ToString()))
                    return false;
            }
            return true;
        }
    {
        List<T> result = new();
        foreach (Type t in currentTypes)
        {
            if (!CheckStaticRules(t, staticRules))
                continue;
            T? instance = (T?) Activator.CreateInstance(t);
            if (instance != null && CheckInstanceRules(instance, instanceRules) && CheckStaticRules(t, staticRules))
                result.Add(instance);
        }
        return [.. result];
    }
}
