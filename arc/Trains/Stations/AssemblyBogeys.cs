using ArcCreate.Materials;
using ArcCreate.Notices;
using ArcCreate.Settings;
using ArcCreate.Trains.Bogeys;
using ArcCreate.Trains.Graph;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Trains.Stations;

internal static class AssemblyBogeys
{
    private const string Messages = "create.train_assembly.";
    private const float PlacingPitch = 0.8f;
    private const float SoundRange = 16.0f;

    internal static bool Use(Level level, BlockPos pos, Player player, InteractionHand hand)
    {
        if (!SettingRights.MayChange(player) || Railway.Of(level) is not { } railway)
            return false;
        int dimension = Railway.GetDimension(level);
        foreach (TrackGraph graph in railway.Graphs)
            foreach (EdgePoint point in graph.Points)
                if (point is StationPoint { IsAssembling: true } station && station.BlockDimension == dimension &&
                    Use(level, station, pos, player, hand))
                    return true;
        return false;
    }

    private static bool Use(Level level, StationPoint station, BlockPos pos, Player player, InteractionHand hand)
    {
        if (!level.HasChunkAt(station.BlockPos) ||
            level.GetBlockEntity(station.BlockPos) is not StationBlockEntity block ||
            block.FindArea() is not { } area || area.FindOffset(pos) is not { } offset)
            return false;
        return area.Accepts(offset)
            ? Place(level, area, offset, player, hand)
            : Resize(level, area, offset);
    }

    private static bool Resize(Level level, AssemblyArea area, int offset)
    {
        for (int i = offset - 1; i <= offset + 1; i++)
        {
            BlockPos pos = area.GetBogey(i);
            BlockState state = level.GetBlockState(pos);
            if (state.GetBlock() is not BogeyBlock)
                continue;
            if (!level.IsClientSide)
            {
                level.SetBlock(pos, BogeyBlock.Resize(state), Block.UpdateAll, false);
                WrenchItem.PlayTurn(level, pos);
            }
            return true;
        }
        return false;
    }

    private static bool Place(Level level, AssemblyArea area, int offset, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!player.Abilities.Instabuild && held.GetItem() != new ItemInstance(CreateMaterials.RailwayCasing).GetItem())
        {
            if (!level.IsClientSide && hand == InteractionHand.MainHand)
                PlayerNotice.Tell(player, Messages + "requires_casing");
            return false;
        }
        BlockPos pos = area.GetBogey(offset);
        if (level.GetBlockState(pos).GetBlock().IsIndestructible())
            return false;
        if (level.IsClientSide)
            return true;
        level.DestroyBlock(pos, true);
        level.SetBlock(pos, CreateBogeys.Small.Along(area.Rear.Axis), Block.UpdateAll, false);
        PlayerNotice.Tell(player, Messages + "bogey_created");
        SoundType sounds = SoundType.Metal;
        level.PlaySound(null, pos, sounds.PlaceSound, SoundSource.Blocks, (sounds.Volume + 1.0f) / 2.0f,
            sounds.Pitch * PlacingPitch, SoundRange);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return true;
    }
}
