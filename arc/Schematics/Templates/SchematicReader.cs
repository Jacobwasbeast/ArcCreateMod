using System.Collections.Generic;
using ArcCreate.Schematics.Files;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Templates;

internal sealed class SchematicReader
{
    private readonly int[] _corner = new int[3];
    private readonly List<CompoundTag> _names = new();
    private readonly List<SchematicEntity> _entities = new();
    private int _version;
    private SchematicTemplate _template;

    private SchematicReader()
    {
    }

    internal static SchematicTemplate Read(byte[] file)
    {
        var reader = new SchematicReader();
        reader.ReadHeader(file);
        reader.Start();
        reader.ReadBlocks(file);
        return reader._template;
    }

    private void ReadHeader(byte[] file)
    {
        using var input = new SchematicInput(file);
        input.Open();
        for (byte type = input.ReadType(out string name); type != Tag.TagEnd; type = input.ReadType(out name))
            switch (name)
            {
                case SchematicTags.Size:
                    input.ReadInts(type, _corner);
                    break;
                case SchematicTags.Version when type == Tag.TagInt:
                    _version = input.ReadInt();
                    break;
                case SchematicTags.Palette:
                    AddNames((ListTag)input.ReadTag(type));
                    break;
                case SchematicTags.Palettes:
                    var palettes = (ListTag)input.ReadTag(type);
                    if (palettes.Size() > 0)
                        AddNames((ListTag)palettes.Get(0));
                    break;
                case SchematicTags.Entities:
                    AddEntities((ListTag)input.ReadTag(type));
                    break;
                default:
                    input.SkipTag(type);
                    break;
            }
    }

    private void AddNames(ListTag names)
    {
        if (_names.Count > 0)
            return;
        for (int i = 0; i < names.Size(); i++)
            _names.Add(names.GetCompound(i));
    }

    private void AddEntities(ListTag entities)
    {
        for (int i = 0; i < entities.Size() && i < SchematicLimits.MostEntities; i++)
        {
            CompoundTag entity = entities.GetCompound(i);
            ListTag pos = entity.GetList(SchematicTags.Pos, Tag.TagDouble);
            if (pos.Size() != _corner.Length || !entity.Contains(SchematicTags.Data, Tag.TagCompound))
                continue;
            var at = new Vec3(pos.GetDouble(0), pos.GetDouble(1), pos.GetDouble(2));
            ListTag block = entity.GetList(SchematicTags.BlockPos, Tag.TagInt);
            _entities.Add(new SchematicEntity(at,
                block.Size() == _corner.Length
                    ? new BlockPos(block.GetInt(0), block.GetInt(1), block.GetInt(2))
                    : new BlockPos(at.X, at.Y, at.Z), entity.GetCompound(SchematicTags.Data)));
        }
    }

    private void Start()
    {
        long cells = 1;
        foreach (int side in _corner)
        {
            SchematicInput.Require(side is > 0 and <= SchematicLimits.LongestSide);
            cells *= side;
        }

        SchematicInput.Require(cells <= SchematicLimits.MostCells && _names.Count < ushort.MaxValue);
        var palette = new BlockState[_names.Count + 1];
        palette[0] = Blocks.Air.DefaultBlockState;
        for (int i = 0; i < _names.Count; i++)
            palette[i + 1] = SchematicBlockNames.Read(_names[i], _version);
        _template = new SchematicTemplate(new BlockPos(_corner[0], _corner[1], _corner[2]), palette);
        _template.Entities.AddRange(_entities);
    }

    private void ReadBlocks(byte[] file)
    {
        using var input = new SchematicInput(file);
        input.Open();
        for (byte type = input.ReadType(out string name); type != Tag.TagEnd; type = input.ReadType(out name))
        {
            if (name != SchematicTags.Blocks)
            {
                input.SkipTag(type);
                continue;
            }

            int count = input.ReadListStart(type, out byte elementType);
            SchematicInput.Require(count == 0 || elementType == Tag.TagCompound);
            for (int i = 0; i < count; i++)
                ReadBlock(input);
        }
    }

    private void ReadBlock(SchematicInput input)
    {
        int state = -1;
        CompoundTag data = null;
        for (byte type = input.ReadType(out string name); type != Tag.TagEnd; type = input.ReadType(out name))
            switch (name)
            {
                case SchematicTags.Pos:
                    input.ReadInts(type, _corner);
                    break;
                case SchematicTags.State when type == Tag.TagInt:
                    state = input.ReadInt();
                    break;
                case SchematicTags.Data when type == Tag.TagCompound:
                    data = (CompoundTag)input.ReadTag(type);
                    break;
                default:
                    input.SkipTag(type);
                    break;
            }

        var pos = new BlockPos(_corner[0], _corner[1], _corner[2]);
        SchematicInput.Require(_template.Contains(pos) && state >= 0 && state < _template.Palette.Length - 1);
        _template.Set(pos, state + 1);
        if (data != null && _template.Palette[state + 1].GetBlock() is IEntityBlock)
            _template.Data[pos] = data;
    }
}
