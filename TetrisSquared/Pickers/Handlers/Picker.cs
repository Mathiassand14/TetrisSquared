namespace TetrisSquared.Pickers.Handlers;

using System.Reflection;
using System.Diagnostics;
using static TetrisSquared.Pickers.Handlers.Finder;
static class Picker
{
    public static bool Update(Type target, ref Type[]? availableTypes, bool restart, bool appendTypes = false, string? path = null)
    {
        if (!restart && availableTypes != null && availableTypes.Length > 0 && !appendTypes)
        {
            return false;
        }
        if (restart || availableTypes != null)
        {
            availableTypes = [];
        }
        Type[] FoundTypes = FindExtends(target, null, path);
        
        if (appendTypes && availableTypes != null)
        {
            availableTypes = [..availableTypes, ..FoundTypes];
        }
        else
        {
            availableTypes = FoundTypes;
        }
        return availableTypes != null && availableTypes.Length > 0;
    }
    public static Type PickType(Type target, ref Type[]? availableTypes, int index = -1){
        if ((availableTypes == null || availableTypes.Length == 0) && !Update(target, ref availableTypes, true))
        {
            throw new InvalidOperationException("No available types. Initialization failed.");
        }
        if (availableTypes == null || availableTypes.Length == 0)
        {
            throw new InvalidOperationException("initialization failed catastrophically.");
        }
        if (index < 0 || index >= availableTypes.Length)
        {
            index = new Random().Next(availableTypes.Length);
        }

        return availableTypes[index];
    }
    public static T? LoadStaticValue<T>(Type target, String fieldName) where T : class
    {
        FieldInfo? field = target.GetField(fieldName);
        if (field == null)
        {
            Debug.WriteLine($"{fieldName}: missing");
            return null;
        }
        if (!field.IsStatic)
        {
            Debug.WriteLine($"{fieldName}: not static");
            return null;
        }
        return (T?)field.GetValue(null);
    }
}