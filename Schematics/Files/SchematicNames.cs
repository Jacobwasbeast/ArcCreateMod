using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ArcCreate.Schematics.Files;

internal static class SchematicNames
{
    internal const string Extension = ".nbt";
    private const string Forbidden = "\\/:*?\"<>|%$";
    private const char Replacement = '_';

    internal static bool IsSafe(string name)
    {
        return name.Length > Extension.Length && name.Length <= SchematicLimits.LongestName &&
               name.EndsWith(Extension, StringComparison.Ordinal) && Clean(name) == name;
    }

    internal static string MakeUnique(string title, IReadOnlyCollection<string> taken)
    {
        int room = SchematicLimits.LongestName - Extension.Length - 4;
        string name = Clean(title);
        if (name.Length > room)
            name = name.Substring(0, room).TrimEnd();
        string unique = name + Extension;
        for (int copy = 0; IsTaken(unique, taken); copy++)
            unique = name + Replacement + copy.ToString(CultureInfo.InvariantCulture) + Extension;
        return unique;
    }

    internal static string GetTitle(string name)
    {
        return name.EndsWith(Extension, StringComparison.Ordinal)
            ? name.Substring(0, name.Length - Extension.Length)
            : name;
    }

    private static bool IsTaken(string name, IReadOnlyCollection<string> taken)
    {
        foreach (string other in taken)
            if (string.Equals(name, other, StringComparison.OrdinalIgnoreCase))
                return true;
        return false;
    }

    private static string Clean(string name)
    {
        var clean = new StringBuilder(name.Length);
        foreach (char letter in name)
            clean.Append(letter < ' ' || Forbidden.IndexOf(letter) >= 0 ? Replacement : letter);
        string trimmed = clean.ToString().Trim().TrimStart('.').TrimStart();
        return trimmed.Length == 0 ? "schematic" : trimmed;
    }
}
