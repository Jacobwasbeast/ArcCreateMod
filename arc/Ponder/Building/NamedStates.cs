using System.Globalization;
using ConsolesForever.Blocks.States;
using ConsolesForever.Nbt;

namespace ArcCreate.Ponder.Building;

internal static class NamedStates
{
    private const string NameTag = "Name";
    private const string PropertiesTag = "Properties";
    private const string True = "true";
    private const string False = "false";

    internal static BlockState Read(string name)
    {
        var tag = new CompoundTag();
        tag.PutString(NameTag, name);
        return NbtUtils.ReadNamedBlockState(tag);
    }

    internal static string Get(this BlockState state, string property)
    {
        return NbtUtils.WriteBlockState(state).GetCompound(PropertiesTag).GetString(property);
    }

    internal static BlockState With(this BlockState state, string property, string value)
    {
        CompoundTag tag = NbtUtils.WriteBlockState(state);
        CompoundTag properties = tag.GetCompound(PropertiesTag);
        if (!properties.Contains(property))
            return state;
        properties.PutString(property, value);
        return NbtUtils.ReadNamedBlockState(tag);
    }

    internal static BlockState With(this BlockState state, string property, int value)
    {
        return state.With(property, value.ToString(CultureInfo.InvariantCulture));
    }

    internal static BlockState Cycle(this BlockState state, string property)
    {
        string value = state.Get(property);
        if (value.Length == 0)
            return state;
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
            return state.With(property, value == True ? False : True);
        BlockState next = state.With(property, number + 1);
        if (next.GetBlock() == state.GetBlock())
            return next;
        next = state.With(property, 0);
        return next.GetBlock() == state.GetBlock() ? next : state.With(property, 1);
    }
}
