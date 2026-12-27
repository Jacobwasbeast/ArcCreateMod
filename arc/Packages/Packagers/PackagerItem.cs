using ArcCreate.Notices;
using ArcCreate.Portable;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Packages.Packagers;

public sealed class PackagerItem : BlockItem
{
    private const string PortableKey = "create.packager.no_portable_storage";

    internal PackagerItem(PackagerBlock block) : base(block)
    {
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockPos at = level.GetBlockState(pos).GetBlock().MayReplaceWithPlace(level, pos)
            ? pos
            : pos.Relative(direction);
        Direction facing = PackagerBlock.FindFacing(level, at, direction, player);
        if (level.GetBlockEntity(at.Relative(facing.GetOpposite())) is not InterfaceBlockEntity)
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        if (!level.IsClientSide)
            PlayerNotice.Tell(player, PortableKey);
        return level.IsClientSide ? InteractionResult.Success : InteractionResult.Fail;
    }
}
