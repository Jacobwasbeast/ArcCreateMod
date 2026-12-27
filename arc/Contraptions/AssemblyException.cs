using System;
using ArcCreate.Equipment.Goggles.Info;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Text;

namespace ArcCreate.Contraptions;

public sealed class AssemblyException : Exception
{
    private const string ErrorTag = "LastException";
    private const string FullKey = "create.";
    private const string TitleKey = "create.gui.assembly.exception";
    private const string KeyTag = "Key";
    private const string ArgumentsTag = "Arguments";
    private const string PositionTag = "Position";
    private const int StringTagType = 8;

    public AssemblyException(string key, params string[] arguments) : base(key)
    {
        Key = key;
        Arguments = arguments;
    }

    public string Key { get; }
    public string[] Arguments { get; }
    public BlockPos? Position { get; private init; }

    internal static AssemblyException Unmovable(BlockPos pos, Block block)
    {
        return new AssemblyException("unmovableBlock", pos.X.ToString(), pos.Y.ToString(), pos.Z.ToString(),
            block.GetDescriptionId(-1))
        {
            Position = pos
        };
    }

    internal static AssemblyException Unloaded(BlockPos pos)
    {
        return new AssemblyException("chunkNotLoaded", pos.X.ToString(), pos.Y.ToString(), pos.Z.ToString())
        {
            Position = pos
        };
    }

    internal void AddInfo(InfoText text)
    {
        text.Add().Tell(TitleKey, InfoColour.Gold);
        foreach (string line in GetMessage().Split('\n'))
            text.AddParagraph(line);
    }

    internal string Describe() => InfoText.Plain(GetMessage());

    private string GetMessage()
    {
        string key = Key.StartsWith(FullKey, StringComparison.Ordinal) ? Key : TitleKey + "." + Key;
        return InfoLine.Fill(key, Array.ConvertAll(Arguments, Translate));
    }

    private static string Translate(string argument) => L10N.GetJavaString(argument) ?? argument;

    internal static void Save(CompoundTag tag, AssemblyException error)
    {
        if (error == null)
            return;
        var saved = new CompoundTag();
        saved.PutString(KeyTag, error.Key);
        var arguments = new ListTag();
        foreach (string argument in error.Arguments)
            arguments.Add(new StringTag(argument));
        saved.Put(ArgumentsTag, arguments);
        if (error.Position is BlockPos pos)
            saved.PutLong(PositionTag, pos.CompressBlockPos());
        tag.Put(ErrorTag, saved);
    }

    internal static AssemblyException Load(CompoundTag tag)
    {
        if (!tag.Contains(ErrorTag))
            return null;
        CompoundTag saved = tag.GetCompound(ErrorTag);
        ListTag list = saved.GetList(ArgumentsTag, StringTagType);
        var arguments = new string[list.Size()];
        for (int i = 0; i < arguments.Length; i++)
            arguments[i] = list.GetString(i);
        return new AssemblyException(saved.GetString(KeyTag), arguments)
        {
            Position = saved.Contains(PositionTag) ? BlockPos.DecompressBlockPos(saved.GetLong(PositionTag)) : null
        };
    }
}
