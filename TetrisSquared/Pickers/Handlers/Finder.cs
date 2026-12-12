namespace TetrisSquared.Pickers.Handlers;

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Loader;
using System.IO;
using System.Diagnostics;
using System.Text.RegularExpressions;

public class Finder: AssemblyLoadContext
{
    public Finder() : base(isCollectible: true) { }
    protected override Assembly Load(AssemblyName assemblyName)
    {
        return null!; // fallback to default load context
    }
    public static Type[] FindExtends(Type targetType, List<Type>? exclusion = null, string? path = null)
    {
        path ??= ResolvePluginDirectory(AppContext.BaseDirectory);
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
    public static string ResolvePluginDirectory(string baseDirectory)
    {
        var output = new DirectoryInfo(Path.GetFullPath(baseDirectory));
        if (!output.Exists)
            throw new DirectoryNotFoundException($"Application output directory '{output.FullName}' does not exist.");

        // if directory path is: $reposRoot/$project/bin/$buildType/$netVersion/
        // go to $repoRoot
        // $netVersion is optional
        Regex r = new(@"^(?<repo>.+?)/(?<project>.+?)/bin/(?<buildType>(Debug)|(Release))(/net(?<netVersion>[1-9][0-9]+\.[0-9]+))?$");
        Match m = r.Match(output.FullName.Replace("\\", "/"));
        if (m.Success)
        {
            string repo = m.Groups["repo"].Value;
            string project = m.Groups["project"].Value;
            string buildType = m.Groups["buildType"].Value;
            string netVersion = "unkown";
            if (m.Groups.TryGetValue("netVersion", out Group? netVersionGroup))
            {
                netVersion = netVersionGroup.Value;
            }
            Debug.WriteLine($"using path: {repo} instead of build dir with config: src.{project} type.{buildType} dotnet.{netVersion}");
            return repo;
        }
        return output.FullName;
    }
}
