using ArcCreate.Schematics.Files;
using ConsolesForever.Core;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Io;

namespace ArcCreate.Schematics.Templates;

internal static class SchematicWriter
{
    private const int DataVersion = 2586;
    private const int Axes = 3;

    internal static byte[] Write(SchematicTemplate template)
    {
        var packed = new PackedOutput();
        var output = new DataOutputStream(packed);
        output.WriteByte(Tag.TagCompound);
        output.WriteUTF("");
        WriteName(output, Tag.TagInt, SchematicTags.Version);
        output.WriteInt(DataVersion);
        WritePos(output, SchematicTags.Size, template.Size);
        var states = new ListTag();
        for (int i = 1; i < template.Palette.Length; i++)
            states.Add(NbtUtils.WriteBlockState(template.Palette[i]));
        WriteTag(output, SchematicTags.Palette, states);
        var entities = new ListTag();
        foreach (SchematicEntity entity in template.Entities)
            entities.Add(entity.Write());
        WriteTag(output, SchematicTags.Entities, entities);
        WriteBlocks(output, template);
        output.WriteByte(Tag.TagEnd);
        packed.Close();
        return packed.GetFile();
    }

    private static void WriteBlocks(DataOutputStream output, SchematicTemplate template)
    {
        int count = 0;
        for (int cell = 0; cell < template.CellCount; cell++)
            if (template.GetIndex(cell) != 0)
                count++;
        WriteName(output, Tag.TagList, SchematicTags.Blocks);
        output.WriteByte(Tag.TagCompound);
        output.WriteInt(count);
        for (int cell = 0; cell < template.CellCount; cell++)
        {
            if (template.GetIndex(cell) == 0)
                continue;
            BlockPos pos = template.GetPos(cell);
            WritePos(output, SchematicTags.Pos, pos);
            WriteName(output, Tag.TagInt, SchematicTags.State);
            output.WriteInt(template.GetIndex(cell) - 1);
            if (template.Data.TryGetValue(pos, out CompoundTag data))
                WriteTag(output, SchematicTags.Data, data);
            output.WriteByte(Tag.TagEnd);
        }
    }

    private static void WritePos(DataOutputStream output, string name, BlockPos pos)
    {
        WriteName(output, Tag.TagList, name);
        output.WriteByte(Tag.TagInt);
        output.WriteInt(Axes);
        output.WriteInt(pos.X);
        output.WriteInt(pos.Y);
        output.WriteInt(pos.Z);
    }

    private static void WriteTag(DataOutputStream output, string name, Tag tag)
    {
        WriteName(output, tag.GetId(), name);
        tag.Write(output);
    }

    private static void WriteName(DataOutputStream output, byte type, string name)
    {
        output.WriteByte(type);
        output.WriteUTF(name);
    }
}
