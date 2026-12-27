using Arc.Api.Transfer;
using ArcCreate.Belts;
using ArcCreate.Logistics;
using ArcCreate.Logistics.Chutes;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Drills;

internal sealed class StoneCollector
{
    private readonly Level _level;
    private readonly IBeltTarget _belt;
    private readonly IStorage<ItemVariant> _hopper;
    private readonly ChuteBlockEntity _chute;

    private StoneCollector(Level level, IBeltTarget belt, IStorage<ItemVariant> hopper, ChuteBlockEntity chute)
    {
        _level = level;
        _belt = belt;
        _hopper = hopper;
        _chute = chute;
    }

    internal static StoneCollector Find(Level level, BlockPos pos)
    {
        BlockPos below = pos.Below();
        BlockEntity under = level.GetBlockEntity(below);
        if (under is IBeltTarget belt)
            return new StoneCollector(level, belt, null, null);
        if (under is HopperBlockEntity)
            return new StoneCollector(level, null, ItemStorage.Sided.Find(level, below, Direction.UP), null);
        return level.GetBlockEntity(pos.Above()) is ChuteBlockEntity { Air.Motion: > 0.0f } chute
            ? new StoneCollector(level, null, null, chute)
            : null;
    }

    internal void Insert(ItemInstance stack)
    {
        if (_belt != null)
            _belt.Receive(new BeltItem(stack, _level.Random), Direction.Down);
        else if (_hopper != null)
            ItemStorages.Insert(_hopper, stack, false, out _);
        else if (_chute.Accepts(stack))
            _chute.SetItem(stack, 0.0f);
    }
}
