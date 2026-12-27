using System;
using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

using ConsolesForever.Nbt;
using ConsolesForever.Levels.Storage.Fixes;

namespace ArcCreate.Equipment.Worldshaping;

internal sealed class ShaperMaterial
{
    private const string BlockTag = "BlockUsed";
    private const string DataTag = "BlockData";
    private const string NameTag = "Name";

    private static readonly Tag<Block> s_safeData = TagRegistry.Block(new Identifier(CreateMod.Id, "safe_nbt"));
    private static readonly string[] s_unfitParts = { "half=upper", "half=lower", "attached=", "hanging=", "part=" };
    private static readonly string[] s_growth = { "age", "honey_level", "hatch", "stage", "level", "extended" };
    private static readonly string[] s_placed = { "decayable", "waterlogged" };

    private readonly CompoundTag _data;

    private ShaperMaterial(BlockState state, CompoundTag data)
    {
        State = state;
        _data = data;
    }

    internal static ShaperMaterial Nothing { get; } = new(Blocks.Air.DefaultBlockState, null);

    internal BlockState State { get; }

    internal static ShaperMaterial Of(ItemInstance shaper)
    {
        if (!IsSet(shaper))
            return null;
        BlockState state = NbtUtils.ReadBlockState(shaper.Tag.GetCompound(BlockTag));
        return new ShaperMaterial(SetLowest(state, s_growth), shaper.Tag.Contains(DataTag)
            ? shaper.Tag.GetCompound(DataTag)
            : null);
    }

    internal static bool IsSet(ItemInstance shaper) => shaper.Tag != null && shaper.Tag.Contains(BlockTag);

    internal static string GetName(ItemInstance shaper) => shaper.Tag.GetCompound(BlockTag).GetString(NameTag);

    internal static bool TrySelect(Level level, BlockPos pos, ItemInstance shaper)
    {
        BlockState state = level.GetBlockState(pos);
        BlockEntity entity = level.GetBlockEntity(pos);
        if (!IsFitting(state) || entity != null && !s_safeData.Contains(state.GetBlock()))
            return false;
        CompoundTag block = NbtUtils.WriteBlockState(SetLowest(state, s_placed));
        CompoundTag data = entity == null ? null : ReadData(entity);
        if (IsSet(shaper) && shaper.Tag.GetCompound(BlockTag).Equals(block) &&
            (data == null ? !shaper.Tag.Contains(DataTag) : data.Equals(shaper.Tag.GetCompound(DataTag))))
            return false;
        if (shaper.Tag == null)
            shaper.SetTag(new CompoundTag());
        shaper.Tag.Put(BlockTag, block);
        if (data == null)
            shaper.Tag.Remove(DataTag);
        else
            shaper.Tag.Put(DataTag, data);
        return true;
    }

    internal void Place(Level level, BlockPos pos)
    {
        level.SetBlockAndUpdate(pos, State);
        if (_data == null || level.GetBlockEntity(pos) is not { } entity)
            return;
        CompoundTag data = _data.Copy();
        data.PutInt("x", pos.X);
        data.PutInt("y", pos.Y);
        data.PutInt("z", pos.Z);
        entity.Load(data);
        entity.SetChanged();
        level.SendBlockUpdated(pos, State, State, (int)UpdateFlag.All, false);
    }

    private static CompoundTag ReadData(BlockEntity entity)
    {
        CompoundTag data = entity.Save(new CompoundTag());
        data.Remove("x");
        data.Remove("y");
        data.Remove("z");
        data.Remove("id");
        return data;
    }

    private static bool IsFitting(BlockState state)
    {
        if (new ItemInstance(state.GetBlock()).IsEmpty())
            return false;
        string name = BlockStateNames.GetName(Block.GetStateId(state));
        foreach (string part in s_unfitParts)
            if (name.Contains(part, StringComparison.Ordinal))
                return false;
        return true;
    }

    private static BlockState SetLowest(BlockState state, string[] names)
    {
        List<Property> properties = state.GetProperties();
        foreach (Property property in properties)
        {
            if (Array.IndexOf(names, property.GetName()) < 0)
                continue;
            foreach (Boxed value in property.GetPossibleValues())
                if (property.GetName(value) is "0" or "false")
                    state = state.SetBoxedValue(property, value);
        }

        return state;
    }
}
