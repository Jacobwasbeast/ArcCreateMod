using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Deployers;
using ArcCreate.Equipment.Grips;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Entities.Players;
using ConsolesForever.GameRules;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;

namespace ArcCreate.Equipment.Blueprints;

public sealed class BlueprintEntity : HangingEntity
{
    private const int LargestSize = 3;
    private const int SectionLimit = LargestSize * LargestSize;
    private const int BlockPixels = 16;
    private const double WallOffset = 0.46875;
    private const double HalfThickness = 1.0 / 32.0;
    private const double UseRange = 8.0;
    private const float PickupVolume = 0.2f;
    private const float SoundRange = 16.0f;
    private const string FacingTag = "Facing";
    private const string OrientationTag = "Orientation";
    private const string SizeTag = "Size";
    private const string RecipesTag = "Recipes";
    private const string XTag = "TileX";
    private const string YTag = "TileY";
    private const string ZTag = "TileZ";
    private const string OpenPrompt = "tooltip.arccreate.set_recipe";
    private const string CraftPrompt = "tooltip.arccreate.craft";
    private const string ClearPrompt = "tooltip.arccreate.clear_recipe";

    private static readonly string[] s_sectionTags = { "0", "1", "2", "3", "4", "5", "6", "7", "8" };
    private static EntityDataAccessor<int> s_placement;
    private static EntityDataAccessor<CompoundTag> s_recipes;

    private readonly BlueprintSection[] _sections = new BlueprintSection[SectionLimit];

    public BlueprintEntity(Level level) : base(level)
    {
        FjDerivedCtorCalls();
    }

    internal BlueprintEntity(Level level, BlockPos pos, Direction facing, Direction orientation) : base(level, pos)
    {
        FjDerivedCtorCalls();
        for (int size = LargestSize; size > 0; size--)
        {
            Place(new BlueprintPlacement(facing, orientation, size));
            if (Survives())
                break;
        }
    }

    internal BlueprintPlacement Placement => new(EntityData.Get(s_placement));

    internal static void DefineData()
    {
        ulong type = CreateBlueprints.EntityType.GetGameType();
        s_placement = SynchedEntityData.DefineId(type, EntityType.Entity, EntityDataSerializers.Int);
        s_recipes = SynchedEntityData.DefineId(type, EntityType.Entity, EntityDataSerializers.CompoundTag);
    }

    internal BlueprintSection GetSection(int index)
    {
        return _sections[index] ??=
            BlueprintSection.Load(EntityData.Get(s_recipes).GetCompound(s_sectionTags[index]));
    }

    internal int FindSection(Vec3 hit) => Placement.FindSection(new Vector3d(hit.X - X, hit.Y - Y, hit.Z - Z));

    internal void SetSection(int index, BlueprintSection section)
    {
        var recipes = EntityData.Get(s_recipes).Copy();
        recipes.Put(s_sectionTags[index], section.Save());
        SetRecipes(recipes);
    }

    internal bool IsUsableBy(Player player) => !Removed && DistanceToSqr(player) <= UseRange * UseRange;

    public override ulong GetType() => CreateBlueprints.EntityType.GetGameType();

    public override int GetWidth() => BlockPixels * Placement.Size;

    public override int GetHeight() => BlockPixels * Placement.Size;

    public override float GetEyeHeight() => 0.0f;

    public override ItemInstance GetCloneItemInstance() => new(CreateBlueprints.Item);

    public override void PlayPlacementSound() => PlaySound(SoundEvents.PaintingPlace, 1.0f, 1.0f);

    public override void DefineSynchedData()
    {
        EntityData.Define(s_placement, BlueprintPlacement.Default.Packed);
        EntityData.Define(s_recipes, new CompoundTag());
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        base.OnSyncedDataUpdated(accessor);
        if (accessor.Id == s_placement.Id)
            Place(Placement);
        else if (accessor.Id == s_recipes.Id)
            Array.Clear(_sections);
    }

    public override void RecalculateBoundingBox()
    {
        BlueprintPlacement placement = Placement;
        Direction facing = placement.Facing;
        X = Pos.X + 0.5 - facing.StepX * WallOffset;
        Y = Pos.Y + 0.5 - facing.StepY * WallOffset;
        Z = Pos.Z + 0.5 - facing.StepZ * WallOffset;
        double shift = placement.Size == 2 ? 0.5 : 0.0;
        double x = X + (placement.Sideways.StepX + placement.Upwards.StepX) * shift;
        double y = Y + (placement.Sideways.StepY + placement.Upwards.StepY) * shift;
        double z = Z + (placement.Sideways.StepZ + placement.Upwards.StepZ) * shift;
        double halfX = facing.Axis == DirectionAxis.X ? HalfThickness : placement.Size * 0.5;
        double halfY = facing.Axis == DirectionAxis.Y ? HalfThickness : placement.Size * 0.5;
        double halfZ = facing.Axis == DirectionAxis.Z ? HalfThickness : placement.Size * 0.5;
        SetBoundingBox(AABB.NewTemp(x - halfX, y - halfY, z - halfZ, x + halfX, y + halfY, z + halfZ));
    }

    public override bool Survives()
    {
        if (Level.GetCollisionAABBs(this, BoundingBox, false, false, false).Count != 0)
            return false;
        BlueprintPlacement placement = Placement;
        BlockPos wall = Pos.Relative(placement.Facing.GetOpposite());
        int start = (placement.Size - 1) / -2;
        for (int side = 0; side < placement.Size; side++)
        for (int up = 0; up < placement.Size; up++)
            if (!CanHangOn(wall.Relative(placement.Sideways, side + start).Relative(placement.Upwards, up + start),
                    placement.Facing))
                return false;
        return Level.GetEntities(this, BoundingBox, HangingEntitySelector, null).Count == 0;
    }

    public override bool SkipAttackInteraction(Entity entity)
    {
        if (entity is not ServerPlayer player || Level.IsClientSide || FindAimedAt(player) is not { } hit)
            return base.SkipAttackInteraction(entity);
        int index = FindSection(hit);
        if (GetSection(index).Display.IsEmpty())
            return base.SkipAttackInteraction(entity);
        SetSection(index, new BlueprintSection());
        return true;
    }

    public override InteractionResult InteractAt(Player player, Vec3 pos, InteractionHand hand)
    {
        if (player is DeployerPlayer)
            return InteractionResult.Pass;
        if (player is not ServerPlayer server || Level.IsClientSide)
            return InteractionResult.Success;
        int index = Placement.FindSection(new Vector3d(pos.X, pos.Y, pos.Z));
        BlueprintSection section = GetSection(index);
        if (section.Display.IsEmpty() || player.GetItemInHand(hand).GetItem() is WrenchItem)
            BlueprintOpening.Open(server, this, index);
        else
            Craft(player, section);
        return InteractionResult.Success;
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder tooltipData)
    {
        bool isSet = !GetSection(FindSection(tooltipData.HitLocation)).Display.IsEmpty() &&
                     tooltipData.ItemInstance.GetItem() is not WrenchItem;
        return isSet ? CraftPrompt : OpenPrompt;
    }

    public override string GetHitTooltip(EntityTooltipDataHolder tooltipData)
    {
        return GetSection(FindSection(tooltipData.HitLocation)).Display.IsEmpty()
            ? base.GetHitTooltip(tooltipData)
            : ClearPrompt;
    }

    public override void DropItem(Entity breaker)
    {
        if (!Level.GetGameRules().GetBoolean((int)GameRulesRule.Doentitydrops))
            return;
        PlaySound(SoundEvents.PaintingBreak, 1.0f, 1.0f);
        if (breaker is Player { Abilities.Instabuild: true })
            return;
        SpawnAtLocation(new ItemInstance(CreateBlueprints.Item), 0.0f);
    }

    public override void MoveTo(double x, double y, double z, float yRot, float xRot) => SetPos(x, y, z);

    public override void LerpTo(double x, double y, double z, float yRot, float xRot, int steps, bool teleport)
    {
        BlockPos pos = Pos.Offset(x - X, y - Y, z - Z);
        SetPos(pos.X, pos.Y, pos.Z);
    }

    public override void SetPos(double x, double y, double z)
    {
        base.SetPos(x, y, z);
        RecalculateBoundingBox();
    }

    public override float Rotate(Rotation rotation)
    {
        float yaw = base.Rotate(rotation);
        BlueprintPlacement placement = Placement;
        Place(placement.IsOnWall
            ? new BlueprintPlacement(Direction, placement.Orientation, placement.Size)
            : new BlueprintPlacement(placement.Facing, rotation.Rotate(placement.Orientation), placement.Size));
        return yaw;
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        BlueprintPlacement placement = Placement;
        tag.PutByte(FacingTag, (byte)placement.Facing.Data3D);
        tag.PutByte(OrientationTag, (byte)placement.Orientation.Data3D);
        tag.PutInt(SizeTag, placement.Size);
        tag.PutInt(XTag, Pos.X);
        tag.PutInt(YTag, Pos.Y);
        tag.PutInt(ZTag, Pos.Z);
        tag.Put(RecipesTag, EntityData.Get(s_recipes).Copy());
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        Pos = new BlockPos(tag.GetInt(XTag), tag.GetInt(YTag), tag.GetInt(ZTag));
        Place(!tag.Contains(FacingTag)
            ? BlueprintPlacement.Default
            : new BlueprintPlacement(Direction.From3DDataValue(tag.GetByte(FacingTag)),
                Direction.From3DDataValue(tag.GetByte(OrientationTag)),
                Math.Clamp(tag.GetInt(SizeTag), 1, LargestSize)));
        SetRecipes(tag.GetCompound(RecipesTag).Copy());
    }

    private void Place(BlueprintPlacement placement)
    {
        if (placement.Packed != EntityData.Get(s_placement))
            EntityData.Set(s_placement, placement.Packed, true);
        Direction = placement.Facing;
        XRot = XRotO = placement.Pitch;
        YRot = YRotO = placement.Yaw;
        RecalculateBoundingBox();
    }

    private void SetRecipes(CompoundTag recipes)
    {
        EntityData.Set(s_recipes, recipes, true);
        Array.Clear(_sections);
    }

    private bool CanHangOn(BlockPos pos, Direction facing)
    {
        BlockState state = Level.GetBlockState(pos);
        return Block.CanSupportCenter(Level, pos, facing) || state.GetMaterial().IsSolid() ||
               DiodeBlock.IsDiode(state);
    }

    private Vec3 FindAimedAt(Player player)
    {
        double reach = ExtendoGripItem.GetEntityReach(player);
        Vec3 eye = player.GetEyePosition(1.0f);
        Vec3 look = player.GetViewVector(1.0f);
        Vec3 target = Vec3.NewTemp(eye.X + look.X * reach, eye.Y + look.Y * reach, eye.Z + look.Z * reach);
        return BoundingBox.Clip(eye, target)?.Location;
    }

    private void Craft(Player player, BlueprintSection section)
    {
        var craft = new BlueprintCraft(player, section);
        bool isFirst = true;
        do
        {
            if (!craft.TryNext())
                break;
            if (isFirst)
                Level.PlaySound(null, player.GetCommandSenderBlockPosition(), SoundEvents.ItemPickup,
                    SoundSource.Players, PickupVolume, 1.0f + Level.Random.NextFloat(), SoundRange);
            craft.Finish();
            isFirst = false;
        } while (player.IsSneaking());
    }
}
