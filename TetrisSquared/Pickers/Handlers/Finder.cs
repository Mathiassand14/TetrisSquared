namespace TetrisSquared.Pickers.Handlers;

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Loader;
using System.IO;
using System.Diagnostics;
public class Finder: AssemblyLoadContext
{
    public Finder() : base(isCollectible: true) { }
    protected override Assembly Load(AssemblyName assemblyName)
    {
        return null!; // fallback to default load context
    }
    public static Type[] FindExtends(Type targetType, List<Type>? exclusion = null, string? path = null)
    {
        path ??= AppContext.BaseDirectory;
        exclusion ??= [];
        Debug.WriteLine($"Searching for Types extending {targetType.Name} in: {path}");
        string[] dllFiles = Directory.GetFiles(path, "*.dll", SearchOption.AllDirectories);
        List<Type> pluginTypes = [];
        for (int i = 0; i < exclusion.Count; i++)
        {
            Debug.WriteLine($"Excluded Types: {{{i}}}", exclusion[i].Name);
        }
        foreach (var dll in dllFiles)
        {
            try
            {
                Assembly assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(dll);
                Type[] types;
                try
                {
                    Debug.WriteLine($"Loading types from assembly: {dll}");
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException ex)
                {
                    Debug.WriteLine($"Warning: something went wrong while loading types from {dll}, {ex.Message}");
                    types = ex.Types!;
                }
                foreach (Type t in types)
                {
                    if (t == null) {
                        Debug.WriteLine($"ignoring null type");
                        continue;
                    }
                    if (!targetType.IsAssignableFrom(t))
                    {
                        Debug.WriteLine($"ignoring type: {t.Name} as it does not extend {targetType.Name}");
                        continue;
                    }
                    if (t.IsAbstract)
                    {
                        Debug.WriteLine($"ignoring type: {t.Name} as it is abstract");
                        continue;
                    }
                    if (exclusion.Contains(t))
                    {
                        Debug.WriteLine($"exluding type: {t.Name}");
                        continue;
                    }
                    pluginTypes.Add(t);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading assembly {dll}: {ex.Message}");
            }
            finally
            {
                Debug.WriteLine($"handled file: {dll}");
            }
        }
        return [.. pluginTypes.Distinct()];
    }
}
