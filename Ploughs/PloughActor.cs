using Arc.Api.Tags;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ArcCreate.Breaking;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Deployers;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building.Falling;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Ploughs;

internal sealed class PloughActor : BreakingActor
{
    private const double Reach = 0.45;
    private const double Middle = 0.5;
    private const double FastThrow = 0.25;
    private const double WitnessReach = 32.0;
    private const string UnbreakableTag = "Unbreakable";

    private static readonly Tag<Block> s_blacklist =
        TagRegistry.Block(new Identifier(CreateMod.Id, "plough_blacklist"));

    private static readonly Tag<Block> s_whitelist =
        TagRegistry.Block(new Identifier(CreateMod.Id, "plough_whitelist"));

    private ItemInstance _hoe;

    protected override bool ThrowsEntities => true;

    public override bool IsActive(ActorContext context)
    {
        return base.IsActive(context) &&
               !context.IsHeadedTowards(AttachedActorBlock.FacingOf(context.State).GetOpposite());
    }

    public override Vector3d GetReach(ActorContext context)
    {
        return Vector3d.StepOf(AttachedActorBlock.FacingOf(context.State)) * Reach;
    }

    public override void Visit(ActorContext context, BlockPos pos)
    {
        base.Visit(context, pos);
        Level level = context.Level;
        if (level.IsClientSide || !level.HasChunkAt(pos.Below()))
            return;
        var centre = new Vec3(pos.X + Middle, pos.Y + Middle, pos.Z + Middle);
        if (level.Clip(centre, new Vec3(centre.X, centre.Y - 1.0, centre.Z)) is { Type: HitResultType.Block } hit)
            DeployerPlayer.For(level).UseTool(_hoe ??= MakeHoe(), hit);
    }

    public override void OnThrown(Entity entity)
    {
        if (entity is not FallingBlockEntity falling || falling.BlockState.GetBlock() is not AnvilBlock ||
            falling.Xd * falling.Xd + falling.Yd * falling.Yd + falling.Zd * falling.Zd < FastThrow * FastThrow)
            return;
        foreach (Player witness in falling.Level.Players)
            if (witness.DistanceToSqr(falling) <= WitnessReach * WitnessReach)
                AndesiteAdvancements.AnvilPlough.AwardTo(witness);
    }

    protected override bool CanBreak(Level level, BlockPos pos, BlockState state)
    {
        Block block = state.GetBlock();
        Material material = state.GetMaterial();
        if (material == Material.Air || material.IsLiquid() || s_blacklist.Contains(block) ||
            level.GetBlockState(pos.Below()).GetBlock() is FarmBlock)
            return false;
        return s_whitelist.Contains(block) || !Collision.Exists(level, pos);
    }

    protected override void OnBroken(ActorContext context, BlockPos pos, BlockState state)
    {
        base.OnBroken(context, pos, state);
        if (state.GetBlock() is SnowLayerBlock)
            ActorItems.Collect(context, new ItemInstance(Items.Snowball, state.GetValue(SnowLayerBlock.Layers), 0));
    }

    private static ItemInstance MakeHoe()
    {
        var hoe = new ItemInstance(Items.DiamondHoe);
        var tag = new CompoundTag();
        tag.PutBoolean(UnbreakableTag, true);
        hoe.SetTag(tag);
        return hoe;
    }
}
