using ArcCreate.Schematics.Templates;
using ArcCreate.Trains.Curves;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Printing;

internal static class CreateBlockData
{
    private const string FilterTag = "Filter";
    private const string MaterialTag = "Material";
    private const string PointsTag = "InteractionPoints";
    private const string PosTag = "Pos";
    private const string LinksTag = "Connections";
    private const string InputTag = "ConnectedInput";
    private const string MembersTag = "Data";
    private const string OffsetTag = "TargetOffset";
    private const string TrackTag = "Track";
    private const string CurveTag = "Curve";
    private const string DirectionTag = "Direction";
    private const string TurnedTag = "Turned";
    private const string FirstTag = "First";
    private const string SecondTag = "Second";
    private const string BlockTag = "Block";
    private const string StartTag = "Start";
    private const string AxisTag = "Axis";
    private const string NormalTag = "Normal";
    private const int TunnelSides = 4;
    private const int LongestCurve = 64;
    private const string X = "X";
    private const string Y = "Y";
    private const string Z = "Z";

    private static readonly string[] s_tunnelFilters = { "Filter0", "Filter1", "Filter2", "Filter3" };

    internal static void Register()
    {
        SchematicPrinter.Defer(Find("gantry_carriage"));
        SchematicPrinter.Defer(Find("mechanical_arm"));
        BlockData.Keep(Find("deployer"), "Mode");
        BlockData.Keep(Find("placard"), "Item");
        BlockData.Keep(Find("analog_lever"), "State");
        BlockData.Keep(Find("sequenced_gearshift"), "Instructions");
        BlockData.Keep(Find("lectern_controller"), "Controller");
        BlockData.Keep(Find("water_wheel"), MaterialTag);
        BlockData.Keep(Find("large_water_wheel"), MaterialTag);
        BlockData.Keep(Find("fluid_tank"), "Window");
        BlockData.Keep(Find("creative_fluid_tank"), "Window", "Content");
        BlockData.Keep(Find("weighted_ejector"), "HorizontalDistance", "VerticalDistance");
        BlockData.Keep(Find("stockpile_switch"), "OnAboveAmount", "OffBelowAmount", "Inverted", "InStacks");
        foreach (string name in new[]
                 {
                     "copycat_step", "copycat_panel", "copycat_bars", "clear_copycat_step", "clear_copycat_panel"
                 })
            Add(name, TurnMaterial, "Item", MaterialTag);
        Add("brass_tunnel", TurnTunnel, s_tunnelFilters);
        Add("mechanical_arm", TurnArm, PointsTag);
        Add("mechanical_crafter", TurnCrafter, InputTag);
        Add("chain_conveyor", TurnConveyor, LinksTag);
        Add("display_link", (data, placement) => placement.TurnPacked(data, OffsetTag), OffsetTag, "TargetLine",
            "Source");
        Add("track_joint", TurnTrack, LinksTag, "Smoothing");
        Add("track_signal", TurnSignal, TrackTag, "Straight", DirectionTag, "Settings");
    }

    private static Block Find(string name) => Block.BlockRegistry.Get(new ResourceLocation(CreateMod.Id, name));

    private static void Add(string name, BlockData.Turning turning, params string[] tags)
    {
        Block block = Find(name);
        BlockData.Keep(block, tags);
        BlockData.Turn(block, turning);
    }

    private static void TurnMaterial(CompoundTag data, SchematicPlacement placement)
    {
        if (data.Contains(MaterialTag))
            data.Put(MaterialTag, NbtUtils.WriteBlockState(
                placement.Apply(NbtUtils.ReadNamedBlockState(data.GetCompound(MaterialTag)))));
    }

    private static void TurnTunnel(CompoundTag data, SchematicPlacement placement)
    {
        var filters = new Tag[TunnelSides];
        for (int side = 0; side < TunnelSides; side++)
        {
            filters[side] = data.Get(FilterTag + side);
            data.Remove(FilterTag + side);
        }

        for (int side = 0; side < TunnelSides; side++)
            if (filters[side] != null)
                data.Put(FilterTag + placement.Apply(Direction.From2DDataValue(side)).Data2D, filters[side]);
    }

    private static void TurnArm(CompoundTag data, SchematicPlacement placement)
    {
        ListTag points = data.GetList(PointsTag, Tag.TagCompound);
        for (int i = 0; i < points.Size(); i++)
            placement.TurnNamed(points.GetCompound(i).GetCompound(PosTag), X, Y, Z);
    }

    private static void TurnCrafter(CompoundTag data, SchematicPlacement placement)
    {
        CompoundTag input = data.GetCompound(InputTag);
        if (input.Contains(X))
            placement.TurnNamed(input, X, Y, Z);
        int[] members = input.GetIntArray(MembersTag);
        for (int i = 0; i + 2 < members.Length; i += 3)
        {
            BlockPos turned = placement.ApplyOffset(new BlockPos(members[i], members[i + 1], members[i + 2]));
            members[i] = turned.X;
            members[i + 1] = turned.Y;
            members[i + 2] = turned.Z;
        }
    }

    private static void TurnConveyor(CompoundTag data, SchematicPlacement placement)
    {
        ListTag links = data.GetList(LinksTag, Tag.TagCompound);
        var turned = new ListTag();
        for (int i = 0; i < links.Size(); i++)
            turned.Add(NbtUtils.WriteBlockPos(placement.ApplyOffset(NbtUtils.ReadBlockPos(links.GetCompound(i)))));
        data.Put(LinksTag, turned);
    }

    private static void TurnTrack(CompoundTag data, SchematicPlacement placement)
    {
        ListTag curves = data.GetList(LinksTag, Tag.TagCompound);
        var turned = new ListTag();
        for (int i = 0; i < curves.Size(); i++)
        {
            CompoundTag curve = curves.GetCompound(i);
            BlockPos end = BlockPos.DecompressBlockPos(curve.GetCompound(SecondTag).GetLong(BlockTag));
            if (end.DistSqr(BlockPos.Zero) > LongestCurve * LongestCurve)
                continue;
            TurnEnd(curve.GetCompound(FirstTag), placement);
            TurnEnd(curve.GetCompound(SecondTag), placement);
            turned.Add(curve);
        }

        data.Put(LinksTag, turned);
    }

    private static void TurnEnd(CompoundTag end, SchematicPlacement placement)
    {
        placement.TurnPacked(end, BlockTag);
        placement.TurnPoint(end, StartTag);
        placement.TurnStep(end, AxisTag);
        placement.TurnStep(end, NormalTag);
    }

    private static void TurnSignal(CompoundTag data, SchematicPlacement placement)
    {
        CompoundTag pick = data.GetCompound(TrackTag);
        placement.TurnPacked(pick, PosTag);
        if (pick.Contains(CurveTag))
            placement.TurnPacked(pick, CurveTag);
        if (data.Get(DirectionTag) is not { } direction)
            return;
        data.Put(TurnedTag, direction.Copy());
        placement.TurnStep(data, TurnedTag);
    }
}
