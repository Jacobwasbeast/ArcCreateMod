using System;
using ArcCreate.Schematics.Files;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Blueprints;

internal readonly record struct Blueprint(
    SchematicKey Key, BlockPos Size, SchematicPlacement Placement, bool IsDeployed)
{
    private const string OwnerTag = "Owner";
    private const string FileTag = "File";
    private const string StampTag = "Stamp";
    private const string SizeTag = "Bounds";
    private const string AnchorTag = "Anchor";
    private const string RotationTag = "Rotation";
    private const string MirrorTag = "Mirror";
    private const string DeployedTag = "Deployed";

    private static readonly Mirror[] s_mirrors = { Mirror.None, Mirror.LeftRight, Mirror.FrontBack };

    internal static Blueprint Of(SchematicKey key, BlockPos size)
    {
        return new Blueprint(key, size, new SchematicPlacement(BlockPos.Zero, Rotation.None, Mirror.None), false);
    }

    internal static Blueprint? Read(ItemInstance stack)
    {
        if (stack.GetItem() is not SchematicItem || stack.Tag == null || !stack.Tag.Contains(FileTag))
            return null;
        CompoundTag tag = stack.Tag;
        var key = new SchematicKey(tag.GetString(OwnerTag), tag.GetString(FileTag), tag.GetInt(StampTag));
        var placement = new SchematicPlacement(BlockPos.DecompressBlockPos(tag.GetLong(AnchorTag)),
            GetRotation(tag.GetByte(RotationTag)), GetMirror(tag.GetByte(MirrorTag)));
        return new Blueprint(key, BlockPos.DecompressBlockPos(tag.GetLong(SizeTag)), placement,
            tag.GetBoolean(DeployedTag));
    }

    internal static Rotation GetRotation(int index) => Rotation.Values[index & Rotation.Values.Length - 1];

    internal static Mirror GetMirror(int index) => s_mirrors[Math.Clamp(index, 0, s_mirrors.Length - 1)];

    internal static int GetIndex(Rotation rotation) => Array.IndexOf(Rotation.Values, rotation);

    internal static int GetIndex(Mirror mirror) => Array.IndexOf(s_mirrors, mirror);

    internal ItemInstance MakeItem()
    {
        var stack = new ItemInstance(CreateSchematics.Schematic);
        Write(stack);
        return stack;
    }

    internal void Write(ItemInstance stack)
    {
        CompoundTag tag = stack.Tag ?? new CompoundTag();
        tag.PutString(OwnerTag, Key.Owner);
        tag.PutString(FileTag, Key.File);
        tag.PutInt(StampTag, Key.Stamp);
        tag.PutLong(SizeTag, Size.CompressBlockPos());
        tag.PutLong(AnchorTag, Placement.Anchor.CompressBlockPos());
        tag.PutByte(RotationTag, (byte)GetIndex(Placement.Rotation));
        tag.PutByte(MirrorTag, (byte)GetIndex(Placement.Mirror));
        tag.PutBoolean(DeployedTag, IsDeployed);
        stack.SetTag(tag);
    }
}
