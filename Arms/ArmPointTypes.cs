using ArcCreate.Arms.Points;
using ArcCreate.Belts;
using ArcCreate.Burners;
using ArcCreate.Crafters;
using ArcCreate.Crushing;
using ArcCreate.Deployers;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Chutes;
using ArcCreate.Logistics.Depots;
using ArcCreate.Logistics.Funnels;
using ArcCreate.Logistics.Tunnels;
using ArcCreate.Machines;
using ArcCreate.Packages.Packagers;
using ArcCreate.Saws;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Arms;

internal static class ArmPointTypes
{
    private const float Middle = 0.5f;
    private const float Table = 14.0f / 16.0f;
    private const float ComposterTop = 13.0f / 16.0f;
    private const float Top = 1.0f;

    private static readonly ArmPointType[] s_all =
    {
        new("basin", (level, pos, state) => state.GetBlock() is BasinBlock, Middle),
        new("belt", (level, pos, state) => state.GetBlock() is BeltBlock &&
            level.GetBlockEntity(pos) is BeltBlockEntity { CarriesFunnels: true } &&
            level.GetBlockState(pos.Above()).GetBlock() is not TunnelBlock, Table,
            make: (type, level, pos) => new BeltPoint(type, level, pos)),
        new("blaze_burner", (level, pos, state) => state.GetBlock() is BurnerBlock, Middle, false,
            (type, level, pos) => new BurnerPoint(type, level, pos)),
        new("chute", (level, pos, state) => state.GetBlock() is BaseChuteBlock, Top),
        new("crafter", (level, pos, state) => state.GetBlock() is CrafterBlock, Middle,
            make: (type, level, pos) => new CrafterPoint(type, level, pos)),
        new("crushing_wheels", (level, pos, state) => state.GetBlock() is CrusherBlock, Top, false),
        new("deployer", (level, pos, state) => state.GetBlock() is DeployerBlock, Middle,
            make: (type, level, pos) => new DeployerPoint(type, level, pos)),
        new("depot", (level, pos, state) => level.GetBlockEntity(pos) is IDepot, Table),
        new("funnel", (level, pos, state) => state.GetBlock() is BaseFunnelBlock { } funnel && funnel.Collects(state),
            Middle, false, (type, level, pos) => new FunnelPoint(type, level, pos)),
        new("millstone", (level, pos, state) => state.GetBlock() is MillstoneBlock, Middle),
        new("packager", (level, pos, state) => state.GetBlock() is PackagerBlock, Middle),
        new("saw", (level, pos, state) => state.GetBlock() is SawBlock &&
            FacingKineticBlock.FacingOf(state) == Direction.UP &&
            level.GetBlockEntity(pos) is SawBlockEntity { Speed: not 0.0f }, Table),
        new("campfire", (level, pos, state) => state.GetBlock() is CampfireBlock, Middle, false,
            (type, level, pos) => new CampfirePoint(type, level, pos)),
        new("composter", (level, pos, state) => state.GetBlock() is ComposterBlock, ComposterTop,
            make: (type, level, pos) => new ComposterPoint(type, level, pos)),
        new("jukebox", (level, pos, state) => state.GetBlock() is JukeboxBlock, Top,
            make: (type, level, pos) => new JukeboxPoint(type, level, pos)),
        new("respawn_anchor", (level, pos, state) => state.GetBlock() is RespawnAnchorBlock, Top, false,
            (type, level, pos) => new AnchorPoint(type, level, pos))
    };

    internal static ArmPointType Get(string name)
    {
        foreach (ArmPointType type in s_all)
            if (type.Name == name)
                return type;
        return null;
    }

    internal static ArmPointType Find(Level level, BlockPos pos)
    {
        foreach (ArmPointType type in s_all)
            if (type.Fits(level, pos, level.GetBlockState(pos)))
                return type;
        return null;
    }

    internal static BlockPos? FindClicked(Level level, BlockPos pos, Direction side)
    {
        if (level.GetBlockState(pos).GetBlock() is not CrushingWheelBlock)
            return Find(level, pos) == null ? null : pos;
        if (level.GetBlockState(pos.Relative(side)).GetBlock() is CrusherBlock)
            return pos.Relative(side);
        foreach (Direction other in Direction.Values)
            if (level.GetBlockState(pos.Relative(other)).GetBlock() is CrusherBlock)
                return pos.Relative(other);
        return null;
    }
}
