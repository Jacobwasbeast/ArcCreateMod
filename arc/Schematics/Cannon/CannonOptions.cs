using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Cannon;

internal readonly record struct CannonOptions(ReplaceMode Mode, bool SkipsMissing, bool ReplacesBlockEntities)
{
    private const int Modes = 4;
    private const string ModeTag = "ReplaceMode";
    private const string SkipTag = "SkipMissing";
    private const string BlockEntitiesTag = "ReplaceBlockEntities";

    internal static CannonOptions Default { get; } = new(ReplaceMode.SolidByAny, false, false);

    internal static CannonOptions Load(CompoundTag tag)
    {
        return new CannonOptions((ReplaceMode)(tag.GetByte(ModeTag) & Modes - 1), tag.GetBoolean(SkipTag),
            tag.GetBoolean(BlockEntitiesTag));
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutByte(ModeTag, (byte)Mode);
        tag.PutBoolean(SkipTag, SkipsMissing);
        tag.PutBoolean(BlockEntitiesTag, ReplacesBlockEntities);
        return tag;
    }

    internal CannonOptions WithNextMode() => this with { Mode = (ReplaceMode)(((int)Mode + 1) % Modes) };
}
