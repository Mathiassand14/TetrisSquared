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
    public static bool CheckStaticRules(Type t, Dictionary<string, Tuple<string[], Type>>? staticRules = null)
    {
        if (staticRules == null)
            return true;
        foreach ((string key, (string[] accepted, Type type)) in staticRules)
        {
            string[] values = accepted;
            Object? staticValue = LoadStaticValue<object>(t, key);
            if (staticValue == null)
                return false;
            if (staticValue.GetType() != type)
                return false;
            if (!values.Contains(Convert.ChangeType(staticValue, type).ToString()))
                return false;
        }
        return true;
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
    public static T? GetItemInstance(int index = -1, Dictionary<string, Tuple<string[], Type>>? staticRules = null, Dictionary<string, Tuple<string[], Type>>? instanceRules = null)
    {
        bool seek = false;
        if (index == -1)
        {
            index = new Random().Next(0, currentTypes?.Length ?? 0);
            seek = true;
        }
        else if (index < 0 || index >= (currentTypes?.Length ?? 0))
        {
            return default;
        }
        if (seek)
        {
            return LinearSeekItemInstance(index, staticRules, instanceRules);
        }
        else
        {
            return LoadSingleItemInstance(index);
        }
        
    }
    private static T? LoadSingleItemInstance(int index)
    {
        Type? t = currentTypes?[index];
        if (t == null)
            return default;
        return (T?) Activator.CreateInstance(t);
    }
    public static T? LinearSeekItemInstance(int startIndex, Dictionary<string, Tuple<string[], Type>>? staticRules = null, Dictionary<string, Tuple<string[], Type>>? instanceRules = null)
    {
        for (int offset = 0; offset < currentTypes?.Length; offset++)
        {
            int index = (startIndex + offset) % (currentTypes?.Length ?? 0);
            Type? t = currentTypes?[index];
            if (t == null)
                continue;
            if (!CheckStaticRules(t, staticRules))
                continue;
            T? instance = (T?) Activator.CreateInstance(t);
            if (instance == null)
                continue;
            if (!CheckInstanceRules(instance, instanceRules))
                continue;
            return instance;
        }
        return default;
    }
}
