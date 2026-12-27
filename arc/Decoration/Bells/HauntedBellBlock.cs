using ArcCreate.Advancements;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Bells;

public sealed class HauntedBellBlock : TollingBellBlock
{
    private const float Volume = 4.0f;

    public HauntedBellBlock() : base(Volume, 1.0f)
    {
    }

    protected override SoundEvent TollSound => CreateBells.HauntedSound;

    protected override void OnRungBy(Player player) => BrassAdvancements.HauntedBell.AwardTo(player);

    internal BlockState CopyPlace(BlockState from)
    {
        return DefaultBlockState.SetValue(Facing(), FacingOf(from)).SetValue(Attachment, from.GetValue(Attachment))
            .SetValue(Powered, from.GetValue(Powered));
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateBells.HauntedType.Instantiate();

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        if (!level.IsClientSide)
            level.AddToTickNextTick(pos, this, 1);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (!level.IsClientSide)
            level.BlockEvent(pos, this, HauntedBellBlockEntity.WakeEvent, 0);
    }
}
