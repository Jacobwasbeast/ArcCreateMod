using System;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Copycats;

public abstract class CopycatBlock : BoxedBlock, IEntityBlock, IWrenchable
{
    private const int FullLight = 15;
    private const double LandingReach = 0.2;
    private const float TurnVolume = 0.75f;
    private const float TurnPitch = 0.95f;
    private const float FillPitch = 0.75f;
    private const float SoundRange = 16.0f;

    protected CopycatBlock(bool isClear, params Property[] properties) : base(Material.Metal, properties)
    {
        IsClear = isClear;
        BlockEntity = true;
    }

    protected static AbstractProperty<int> Light { get; } =
        (AbstractProperty<int>)IntegerProperty.Create("light", 0, FullLight);

    internal bool IsClear { get; }
    internal CopycatBlock Twin { get; private set; }

    internal void SetTwin(CopycatBlock twin)
    {
        Twin = twin;
        twin.Twin = this;
    }

    internal virtual bool AcceptsAnyway(BlockState material) => false;

    internal abstract bool IsAlike(BlockState state, BlockState other);

    internal abstract bool CanHide(BlockState state, Direction face);

    internal abstract bool Covers(BlockState state, BlockState other, Direction side);

    internal abstract bool CanJoin(BlockState state, BlockState other, BlockPos pos, BlockPos otherPos);

    internal abstract bool IsApart(BlockState state, BlockState other, BlockPos pos, BlockPos otherPos,
        Direction face);

    internal virtual bool Hides(BlockState state, BlockState other, BlockState material, BlockState otherMaterial,
        Direction side)
    {
        return CopycatMaterials.Blend(material, otherMaterial) && Covers(state, other, side);
    }

    internal bool AlwaysDraws(BlockState state, Direction face) => CanHide(state, face.GetOpposite());

    internal void Refit(Level level, CopycatBlockEntity entity, BlockState state)
    {
        CopycatBlock block = CopycatMaterials.IsClear(entity.Material) == IsClear ? this : Twin;
        BlockState fitted = CopyShape(state, block.DefaultBlockState)
            .SetValue(Light, Math.Min(entity.Material.GetLightEmission(), FullLight));
        if (fitted == state)
            return;
        if (block == this)
        {
            level.SetBlock(entity.Pos, fitted, UpdateAll, false);
            return;
        }

        entity.IsRefitting = true;
        level.SetBlock(entity.Pos, fitted, UpdateAll, false);
        entity.IsRefitting = false;
        entity.ClearRemoved();
        level.SetBlockEntity(entity.Pos, entity);
    }

    protected abstract BlockState CopyShape(BlockState from, BlockState to);

    protected abstract bool Extend(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        float hitX, float hitY, float hitZ);

    protected virtual BlockState Prepare(BlockState material, BlockState state, Player player, float hitY) => material;

    public BlockEntity NewBlockEntity(Level level, int data) => CreateCopycats.CopycatType.Instantiate();

    public override int GetLightEmission(BlockState state) => state.GetValue(Light);

    public override int GetRenderLayer() => IsClear ? RenderLayers.Translucent : RenderLayers.Solid;

    public override bool CanContainLiquid(BlockState state) => true;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override Item GetResource(BlockState state, Random random, int lootBonus)
    {
        return Item.ByBlock(IsClear ? Twin : this);
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        BlockState material = CopycatMaterials.Get(level, pos);
        return CopycatMaterials.IsPlain(material)
            ? new ItemInstance(Item.ByBlock(IsClear ? Twin : this))
            : material.GetBlock().GetCloneItemInstance(level, pos, material);
    }

    public override float GetDestroyProgress(BlockState state, Player player, Level level, BlockPos pos)
    {
        BlockState material = CopycatMaterials.Get(level, pos);
        return material.GetBlock().GetDestroyProgress(material, player, level, pos);
    }

    public override float GetExplosionResistance(BlockState state, LevelSource levelSource, BlockPos pos, Entity entity)
    {
        BlockState material = CopycatMaterials.Get(levelSource, pos);
        return material.GetBlock().GetExplosionResistance(material, levelSource, pos, entity);
    }

    public override float GetFriction(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        BlockState material = CopycatMaterials.Get(levelSource, pos);
        return material.GetBlock().GetFriction(material, levelSource, pos);
    }

    public override BlockState GetParticleState(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return CopycatMaterials.Get(levelSource, pos);
    }

    public override SoundType GetSoundType(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        BlockState material = CopycatMaterials.Get(levelSource, pos);
        return material.GetBlock().GetSoundType(material, levelSource, pos);
    }

    public override void FallOn(Level level, BlockPos pos, Entity entity, float fallDistance)
    {
        CopycatMaterials.Get(level, pos).GetBlock().FallOn(level, pos, entity, fallDistance);
    }

    public override void UpdateEntityAfterFallOn(Level level, Entity entity)
    {
        var pos = new BlockPos(entity.X, entity.Y - LandingReach, entity.Z);
        CopycatMaterials.Get(level, pos).GetBlock().UpdateEntityAfterFallOn(level, entity);
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        if (level.IsClientSide || placer is not Player player ||
            level.GetBlockEntity(pos) is not CopycatBlockEntity copycat)
            return;
        ItemInstance offhand = player.GetOffhandItem();
        BlockState material = CopycatMaterials.Find(this, level, pos, offhand,
            Direction.FromVec3(placer.GetViewVector(1.0f)));
        if (material == null)
            return;
        copycat.Fill(material, offhand);
        if (!player.Abilities.Instabuild)
            offhand.Shrink(1);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance stack = player.GetItemInHand(hand);
        if (!player.IsSneaking() && player.Abilities.MayBuild && !stack.IsEmpty() &&
            stack.GetItem() is BlockItem { Block: CopycatBlock held } && (held == this || held == Twin))
            return Extend(level, pos, state, player, hand, hitX, hitY, hitZ);
        BlockState material = CopycatMaterials.Find(this, level, pos, stack, direction);
        if (material == null || level.GetBlockEntity(pos) is not CopycatBlockEntity copycat)
            return false;
        if (copycat.Material.GetBlock() == material.GetBlock())
            return Turn(level, pos, copycat);
        if (!CopycatMaterials.IsPlain(copycat.Material))
            return false;
        if (level.IsClientSide)
            return true;
        material = Prepare(material, state, player, hitY);
        copycat.Fill(material, stack);
        level.PlaySound(null, pos, material.GetBlock().GetSoundType().PlaceSound, SoundSource.Blocks, 1.0f, FillPitch,
            SoundRange);
        if (!player.Abilities.Instabuild)
            stack.Shrink(1);
        return true;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (level.GetBlockEntity(pos) is not CopycatBlockEntity copycat || CopycatMaterials.IsPlain(copycat.Material))
            return false;
        if (!player.Abilities.Instabuild)
            player.Inventory.PlaceItemBackInInventory(level, copycat.Consumed);
        level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, GetStateId(copycat.Material));
        copycat.Clear();
        return true;
    }

    public override bool PlayerWillDestroy(Level level, BlockPos pos, BlockState state, Player player)
    {
        if (player.Abilities.Instabuild && level.GetBlockEntity(pos) is CopycatBlockEntity copycat)
            copycat.Consumed = ItemInstance.Empty;
        return base.PlayerWillDestroy(level, pos, state, player);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is CopycatBlockEntity { IsRefitting: false } copycat &&
            !copycat.Consumed.IsEmpty())
            PopResource(level, pos, copycat.Consumed);
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    protected bool PlaceAlike(Level level, BlockState state, Player player, InteractionHand hand, BlockPos last,
        Direction side)
    {
        if (!PlacementAssist.Place(player, level, hand, last, side))
            return false;
        BlockPos pos = last.Relative(side);
        BlockState placed = level.GetBlockState(pos);
        if (placed.GetBlock() is CopycatBlock)
            level.SetBlock(pos, CopyShape(state, placed), UpdateAll, false);
        return true;
    }

    protected static int GetOffset(BlockPos pos, BlockPos otherPos, DirectionAxis axis)
    {
        if (axis == DirectionAxis.Y)
            return pos.Y - otherPos.Y;
        return axis == DirectionAxis.X ? pos.X - otherPos.X : pos.Z - otherPos.Z;
    }

    private static bool Turn(Level level, BlockPos pos, CopycatBlockEntity copycat)
    {
        BlockState turned = MaterialTurning.Turn(copycat.Material);
        if (turned == null)
            return false;
        if (level.IsClientSide)
            return true;
        copycat.SetMaterial(turned);
        level.PlaySound(null, pos, SoundEvents.ItemframeAddItem, SoundSource.Blocks, TurnVolume, TurnPitch, SoundRange);
        return true;
    }
}
