using System;
using System.Collections.Generic;
using System.Text;
using Arc;
using Arc.Api.Saving;
using ConsolesForever.Platform;

namespace ArcCreate.Schematics.Files;

internal sealed class SchematicFolder
{
    private const string OrderFile = "order.txt";
    private const string Uploads = "/uploaded/";

    private readonly string _path;

    private SchematicFolder(string path)
    {
        _path = path;
    }

    internal static SchematicFolder Local => new(Root);
    internal string Path => _path;

    private static string Root => ArcLoader.Instance.ConfigDir + "/" + CreateMod.Id + "/schematics";

    internal static SchematicFolder UploadedBy(string owner)
    {
        var clean = new StringBuilder(owner.Length);
        foreach (char letter in owner)
            clean.Append(IsPlain(letter) ? letter : '_');
        return new SchematicFolder(Root + Uploads + clean);
    }

    internal void Create()
    {
        int start = 1;
        for (int end = _path.IndexOf('/', start); end >= 0; end = _path.IndexOf('/', end + 1))
            GamePlatform.FileApi.CreateDirectoryA(_path.Substring(0, end), IntPtr.Zero);
        GamePlatform.FileApi.CreateDirectoryA(_path, IntPtr.Zero);
    }

    internal List<string> List()
    {
        var names = new List<string>();
        foreach (string path in SavedFiles.List(_path))
        {
            string name = path.Substring(path.LastIndexOf('/') + 1);
            if (SchematicNames.IsSafe(name))
                names.Add(name);
        }

        names.Sort(NaturalOrder.Instance);
        return names;
    }

    internal byte[] Read(string name) => SchematicNames.IsSafe(name) ? SavedFiles.Read(Find(name)) : null;

    internal bool Has(string name) => SchematicNames.IsSafe(name) && SavedFiles.Exists(Find(name));

    internal void Write(string name, byte[] file)
    {
        if (SchematicNames.IsSafe(name))
            SavedFiles.Write(Find(name), file);
    }

    internal void Keep(string name, byte[] file, int most)
    {
        if (!SchematicNames.IsSafe(name))
            return;
        List<string> order = ReadOrder();
        order.Remove(name);
        while (order.Count >= most)
        {
            SavedFiles.Delete(Find(order[0]));
            order.RemoveAt(0);
        }

        order.Add(name);
        SavedFiles.Write(Find(name), file);
        SavedFiles.Write(Find(OrderFile), Encoding.UTF8.GetBytes(string.Join('\n', order)));
    }

    private List<string> ReadOrder()
    {
        List<string> present = List();
        var order = new List<string>();
        if (SavedFiles.Read(Find(OrderFile)) is { } bytes)
            foreach (string name in Encoding.UTF8.GetString(bytes).Split('\n'))
                if (present.Remove(name))
                    order.Add(name);
        present.AddRange(order);
        return present;
    }

    private string Find(string name) => _path + "/" + name;

    private static bool IsPlain(char letter)
    {
        return letter is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' or '-' or '_';
    }
}
