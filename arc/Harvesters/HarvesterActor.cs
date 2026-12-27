using System.Collections.Generic;
using ArcCreate.Breaking;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Harvesters;

internal sealed class HarvesterActor : ActorBehaviour
{
    private const double Reach = 0.45;
    private const double BladeRadius = 6.5 / 16.0;
    private const float LeafEffectChance = 0.45f;

    public override bool IsActive(ActorContext context)
    {
        return base.IsActive(context) &&
               !context.IsHeadedTowards(AttachedActorBlock.FacingOf(context.State).GetOpposite());
    }

    public override Vector3d GetReach(ActorContext context)
    {
        return Vector3d.StepOf(AttachedActorBlock.FacingOf(context.State)) * Reach;
    }

    public override bool Clears(Level level, BlockPos pos, BlockState state)
    {
        return CropRules.IsRipeCrop(level, pos, state) || CropRules.IsCuttable(level, pos, state);
    }

    public override void Tick(ActorContext context)
    {
        if (context.Level.IsClientSide)
            ActorSpin.Of(context).Roll(context, BladeRadius);
    }

    public override void Visit(ActorContext context, BlockPos pos)
    {
        Level level = context.Level;
        if (level.IsClientSide)
            return;
        BlockState state = level.GetBlockState(pos);
        if (!CropRules.IsHarvestable(state))
            return;
        bool isCrop = CropRules.IsRipeCrop(level, pos, state);
        if (!isCrop && !CropRules.IsCuttable(level, pos, state))
            return;
        ItemInstance seed = isCrop && WorldRules.IsOn(level, WorldRules.Replants)
            ? state.GetBlock().GetCloneItemInstance(level, pos, state)
            : ItemInstance.Empty;
        BlockState cut = CropRules.Cut(level, pos, state);
        foreach (ItemInstance drop in Harvest(level, pos, state))
        {
            if (!seed.IsEmpty() && drop.SameItem(seed))
            {
                drop.Shrink(1);
                seed = ItemInstance.Empty;
            }

            ActorItems.Collect(context, drop);
        }

        if (cut.GetMaterial() != Material.Air && cut.GetBlock().CanSurvive(level, pos, cut))
            level.SetBlock(pos, cut, Block.UpdateAll, false);
    }

    private static List<ItemInstance> Harvest(Level level, BlockPos pos, BlockState state)
    {
        if (state.GetBlock() is not LeafBlock leaves)
            return BlockDrops.Destroy(level, pos, state);
        BlockDrops.Destroy(level, pos, state, LeafEffectChance);
        return new List<ItemInstance> { leaves.GetSilkTouchItemInstance(state) };
    }
}
