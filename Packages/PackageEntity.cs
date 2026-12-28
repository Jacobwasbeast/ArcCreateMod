using System;
using Arc.Api.Entity;
using ArcCreate.Logistics.Chutes;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcCreate.Packages;

public sealed class PackageEntity : LivingEntity
{
    private const string BoxTag = "Box";
    private const double Health = 5.0;
    private const int SettleTime = 30;
    private const int SettleStep = 3;
    private const int TightSettling = 20;
    private const int BurnTime = 5;
    private const float BurnDamage = 0.15f;
    private const float Burnt = 0.5f;
    private const float FullTurn = 360.0f;
    private const float QuarterTurn = 90.0f;
    private const double SlowDown = 0.75;
    private const double FallSlowDown = 0.25;
    private const double PullIn = 0.2;
    private const double DropSpeed = 1.5;
    private const double StackGap = 0.125;
    private const float PickUpVolume = 0.2f;
    private const float PickUpPitch = 0.75f;
    private const float SoundRange = 16.0f;

    private static readonly NonNullList<ItemInstance> s_nothingWorn =
        NonNullList<ItemInstance>.WithSize(4, ItemInstance.Empty);

    private static EntityDataAccessor<ItemInstance> s_box;

    private int _settling = SettleTime;

    public PackageEntity(Level level) : base(level)
    {
        FjDerivedCtorCalls();
        YRot = YRotO = level.Random.NextFloat() * FullTurn;
        SetYHeadRot(YRot);
        SetYBodyRot(YRot);
        FitBox();
    }

    internal PackageEntity(Level level, double x, double y, double z, ItemInstance box) : this(level)
    {
        SetBox(box);
        MoveTo(x, y, z, YRot, 0.0f);
    }

    internal ItemInstance Box => EntityData.Get(s_box);
    internal Player ThrownBy { get; set; }

    internal static void DefineData()
    {
        s_box = SynchedEntityData.DefineId(CreatePackages.EntityType.GetGameType(), EntityType.LivingEntity,
            EntityDataSerializers.ItemInstance);
    }

    internal static void Replace(ItemEntity dropped)
    {
        Level level = dropped.Level;
        var package = new PackageEntity(level, dropped.X, dropped.Y, dropped.Z, dropped.GetItem())
        {
            Xd = dropped.Xd * DropSpeed,
            Yd = dropped.Yd * DropSpeed,
            Zd = dropped.Zd * DropSpeed
        };
        if (level.GetBlockState(new BlockPos(dropped.X, dropped.Y + 0.5, dropped.Z)).GetBlock() is BaseChuteBlock)
            package.YRot = Straighten(package.YRot);
        dropped.Remove();
        level.AddEntity(package);
    }

    internal bool Settle(Vec3 spot)
    {
        Xd *= SlowDown;
        Yd *= SlowDown * FallSlowDown;
        Zd *= SlowDown;
        SetPos(X + (spot.X - X) * PullIn, Y + (spot.Y - Y) * PullIn, Z + (spot.Z - Z) * PullIn);
        YRot += Mth.WrapDegrees(Straighten(YRot) - YRot) * 0.5f;
        return Settle();
    }

    internal bool Settle()
    {
        _settling = Math.Max(_settling - SettleStep, 0);
        return _settling == 0;
    }

    public override ulong GetType() => CreatePackages.EntityType.GetGameType();

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_box, ItemInstance.Empty);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        base.OnSyncedDataUpdated(accessor);
        if (accessor.Id == s_box.Id)
            FitBox();
    }

    public override void Tick()
    {
        _settling = Math.Min(_settling + 1, SettleTime);
        base.Tick();
        if (!Level.IsClientSide && !PackageItem.IsPackage(Box))
            Remove();
    }

    public override AABB GetCollideAgainstBox(Entity entity)
    {
        return entity is PackageEntity && entity.BoundingBox.MaxY < BoundingBox.MinY + StackGap
            ? entity.BoundingBox
            : null;
    }

    public override void Push(Entity entity)
    {
        if (entity is not PackageEntity)
            ThrownBy = null;
        if (entity is PackageEntity
                ? entity.BoundingBox.MinY < BoundingBox.MaxY
                : entity.BoundingBox.MinY <= BoundingBox.MinY)
            base.Push(entity);
    }

    public override double GetRideHeight() => BbHeight;

    public override bool Interact(Player player, InteractionHand hand)
    {
        if (!player.GetItemInHand(hand).IsEmpty())
            return false;
        if (Level.IsClientSide)
            return true;
        player.SetItemInHand(hand, Box.Copy());
        Level.PlaySound(null, new BlockPos(this), SoundEvents.ItemPickup, SoundSource.Players, PickUpVolume,
            PickUpPitch + Level.Random.NextFloat(), SoundRange);
        Remove();
        return true;
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder tooltipData)
    {
        return tooltipData.ItemInstance.IsEmpty() ? StringId.TooltipsPickupGeneric : null;
    }

    public override ItemInstance GetCloneItemInstance() => Box.Copy();

    public override void OnInsideBlock(BlockState state)
    {
        base.OnInsideBlock(state);
        if (!Level.IsClientSide && !Removed && state.GetMaterial() == Material.Water)
            Burst();
    }

    public override void CauseFallDamage(float fallDistance, float damageMultiplier)
    {
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        if (Level.IsClientSide || Removed || source.GetEntity() is Player { Abilities.MayBuild: false })
            return false;
        if (source.BypassInvulFlag)
        {
            Remove();
            return false;
        }

        if (source == DamageSource.Fall || IsInvulnerableTo(source) ||
            source == DamageSource.InWall && (IsPassenger() || _settling < TightSettling))
            return false;
        if (source.Fire && !source.Explosion)
        {
            Burn();
            return false;
        }

        Burst();
        return source.GetDirectEntity() is Arrow arrow && arrow.GetPierceLevel() > 0;
    }

    public override SoundEvent GetHurtSound(DamageSource source) => null;

    public override SoundEvent GetDeathSound() => null;

    public override HumanoidArm GetMainArm() => HumanoidArm.Right;

    public override bool IsAffectedByPotions() => false;

    public override NonNullList<ItemInstance> GetArmorSlots() => s_nothingWorn;

    public override ItemInstance GetItemSlot(EquipmentSlot slot)
    {
        return slot == EquipmentSlot.Mainhand ? Box : ItemInstance.Empty;
    }

    public override void SetItemSlot(EquipmentSlot slot, ItemInstance itemInstance)
    {
        if (slot == EquipmentSlot.Mainhand)
            SetBox(itemInstance);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.Put(BoxTag, Box.Save(new CompoundTag()));
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        SetBox(new ItemInstance(tag.GetCompound(BoxTag)));
    }

    private static float Straighten(float yaw) => (int)yaw / (int)QuarterTurn * QuarterTurn;

    private void SetBox(ItemInstance box)
    {
        ItemInstance held = box.IsEmpty() ? ItemInstance.Empty : box.Copy();
        if (!held.IsEmpty())
            held.SetCount(1);
        EntityData.Set(s_box, held, true);
        FitBox();
    }

    private void FitBox()
    {
        if (Box.GetItem() is not PackageItem package)
            return;
        SetSize(package.Style.Width, package.Style.Height);
        SetPos(X, Y, Z);
    }

    private void Burn()
    {
        if (!IsOnFire())
        {
            SetSecondsOnFire(BurnTime);
            return;
        }

        float left = GetHealth() - BurnDamage;
        if (left <= Burnt)
            Burst();
        else
            SetHealth(left);
    }

    private void Burst()
    {
        ItemInstance box = Box;
        Remove();
        Vec3 middle = Vec3.NewTemp(X, Y + BbHeight / 2.0, Z);
        PackageOpening.PlayPop(Level, new BlockPos(this));
        PackageOpening.Scatter(Level, box, middle);
        PackageOpening.Open(Level, box, Vec3.NewTemp(X, Y, Z), stack => SpawnAtLocation(stack, 0.0f));
    }
}
