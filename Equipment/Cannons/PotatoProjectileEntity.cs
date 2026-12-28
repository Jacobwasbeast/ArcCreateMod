using System;
using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs.Bosses;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Network.Packets.Clientbound.Levels;

namespace ArcCreate.Equipment.Cannons;

public sealed class PotatoProjectileEntity : Entity
{
    private const string ItemTag = "Item";
    private const string DamageTag = "AdditionalDamage";
    private const string KnockbackTag = "AdditionalKnockback";
    private const string RecoveryTag = "Recovery";
    private const string OwnerTag = "Owner";
    private const int NoOwner = -1;
    private const double Pull = 0.05;
    private const double StuckPull = 0.007;
    private const double StuckLeeway = 0.1;
    private const double Thrust = 0.1;
    private const double WaterDrag = 0.8;
    private const double HitMargin = 0.3;
    private const double TrailLift = 0.5;
    private const double KnockbackShare = 0.6;
    private const double CrumbSpeed = 0.25;
    private const float TurnShare = 0.2f;
    private const float PickRadius = 1.0f;
    private const int Bubbles = 4;
    private const int Crumbs = 7;
    private const int SafeTicks = 10;
    private const int FastReload = 10;
    private const int BurnSeconds = 5;

    private static readonly int[] s_trail = { 1000, 10000 };
    private static EntityDataAccessor<ItemInstance> s_ammo;
    private static EntityDataAccessor<int> s_owner;

    private string _ownerId = "";
    private float _damageFactor = 1.0f;
    private float _extraKnockback;
    private bool _hasLeftOwner;
    private Entity _stuckIn;
    private Vector3d _stuckAt;
    private double _stuckSpeed;

    public PotatoProjectileEntity(Level level) : base(level, true)
    {
        BlocksSpawning = false;
        FjDerivedCtorCalls();
        SetSize(CreateCannons.ProjectileSize, CreateCannons.ProjectileSize);
    }

    internal PotatoProjectileEntity(Level level, Player owner, ItemInstance ammo) : this(level)
    {
        _ownerId = owner.GetUUID();
        EntityData.Set(s_owner, owner.Id, true);
        SetAmmo(ammo);
    }

    internal ItemInstance Ammo => EntityData.Get(s_ammo);
    internal ProjectileType Kind => ProjectileTypes.Find(Ammo) ?? ProjectileTypes.Fallback;
    internal float RecoveryChance { get; set; }
    internal bool IsStuck => _stuckIn != null && _stuckIn.IsAlive();
    internal Vector3d StuckAt => _stuckAt;

    private Vector3d Motion
    {
        get => new(Xd, Yd, Zd);
        set => (Xd, Yd, Zd) = (value.X, value.Y, value.Z);
    }

    private Vector3d Position => new(X, Y, Z);

    internal static void DefineData()
    {
        ulong type = CreateCannons.ProjectileEntity.GetGameType();
        s_ammo = SynchedEntityData.DefineId(type, EntityType.Entity, EntityDataSerializers.ItemInstance);
        s_owner = SynchedEntityData.DefineId(type, EntityType.Entity, EntityDataSerializers.Int);
    }

    internal void Launch(Vector3d from, Vector3d motion)
    {
        MoveTo(from.X, from.Y, from.Z, 0.0f, 0.0f);
        Motion = motion;
    }

    internal void Strengthen(float damageFactor, float extraKnockback)
    {
        _damageFactor = damageFactor;
        _extraKnockback = extraKnockback;
    }

    public override ulong GetType() => CreateCannons.ProjectileEntity.GetGameType();

    public override void DefineSynchedData()
    {
        EntityData.Define(s_ammo, ItemInstance.Empty);
        EntityData.Define(s_owner, NoOwner);
    }

    public override bool IsPickable() => true;

    public override float GetPickRadius() => PickRadius;

    public override bool ShouldTick() => true;

    public override void LerpMotion(double xd, double yd, double zd) => Motion = new Vector3d(xd, yd, zd);

    public override void Tick()
    {
        ProjectileType type = Kind;
        if (IsStuck)
            Slide(type);
        else
            Motion = (Motion - new Vector3d(0.0, Pull * type.Gravity, 0.0)) * type.Drag;
        (XOld, YOld, ZOld) = (X, Y, Z);
        base.Tick();
        FindHit();
        Fly();
    }

    public override bool Hurt(DamageSource source, float damage)
    {
        if (source.Fire || IsInvulnerableTo(source))
            return false;
        Pop(Position);
        Remove();
        return true;
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        tag.Put(ItemTag, Ammo.Save(new CompoundTag()));
        tag.PutFloat(DamageTag, _damageFactor);
        tag.PutFloat(KnockbackTag, _extraKnockback);
        tag.PutFloat(RecoveryTag, RecoveryChance);
        tag.PutString(OwnerTag, _ownerId);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        SetAmmo(new ItemInstance(tag.GetCompound(ItemTag)));
        _damageFactor = tag.GetFloat(DamageTag);
        _extraKnockback = tag.GetFloat(KnockbackTag);
        RecoveryChance = tag.GetFloat(RecoveryTag);
        _ownerId = tag.GetString(OwnerTag);
    }

    private void SetAmmo(ItemInstance ammo) => EntityData.Set(s_ammo, ammo, true);

    private Entity GetOwner()
    {
        if (Level.GetEntity(EntityData.Get(s_owner)) is { } owner)
            return owner;
        return _ownerId.Length == 0 ? null : Level.GetPlayerByUUID(_ownerId);
    }

    private void Slide(ProjectileType type)
    {
        if (Y < _stuckIn.Y - StuckLeeway)
        {
            Pop(Position);
            Remove();
            return;
        }

        _stuckSpeed += StuckPull * type.Gravity;
        _stuckAt -= new Vector3d(0.0, _stuckSpeed, 0.0);
        SetPos(_stuckIn.X + _stuckAt.X, _stuckIn.Y + _stuckAt.Y, _stuckIn.Z + _stuckAt.Z);
    }

    private void Fly()
    {
        ProjectileUtil.RotateTowardsMovement(this, TurnShare);
        Vector3d motion = Motion;
        Vector3d next = Position + motion;
        double drag = 1.0;
        if (IsInWater())
        {
            drag = WaterDrag;
            for (int i = 0; i < Bubbles; i++)
                Level.AddParticle(ParticleType.ParticleBubble, next.X - motion.X * CrumbSpeed,
                    next.Y - motion.Y * CrumbSpeed, next.Z - motion.Z * CrumbSpeed, motion.X, motion.Y, motion.Z,
                    Array.Empty<int>());
        }

        Motion = (motion + motion.Normalize() * Thrust) * drag;
        if (Level.IsClientSide)
            Level.AddParticle(CreateMod.ChuteAir, next.X, next.Y + TrailLift, next.Z, 0.0, 0.0, 0.0, s_trail);
        SetPos(next.X, next.Y, next.Z);
    }

    private void FindHit()
    {
        Vector3d motion = Motion;
        if (motion.LengthSquared == 0.0)
            return;
        Vector3d to = Position + motion;
        HitResult wall = Level.Clip(Vec3.NewTemp(X, Y, Z), Vec3.NewTemp(to.X, to.Y, to.Z), false, true, false, false,
            null, false);
        if (wall != null && wall.Type == HitResultType.Block)
            to = new Vector3d(wall.Location.X, wall.Location.Y, wall.Location.Z);
        else
            wall = null;
        if (FindTarget(motion, ref to) is { } target)
            HitEntity(target, to);
        else if (wall != null)
            HitBlock(wall, to);
    }

    private Entity FindTarget(Vector3d motion, ref Vector3d to)
    {
        Entity owner = GetOwner();
        _hasLeftOwner = _hasLeftOwner || owner == null || !Touches(owner, motion);
        List<Entity> around = Level.GetEntities(this,
            BoundingBox.Expand(motion.X, motion.Y, motion.Z).Grow(1.0), null);
        Entity nearest = null;
        Vector3d from = Position;
        double reach = (to - from).LengthSquared;
        foreach (Entity entity in around)
        {
            if (!entity.IsPickable() || !_hasLeftOwner && IsSameRide(owner, entity))
                continue;
            HitResult hit = entity.BoundingBox.Grow(HitMargin).Clip(Vec3.NewTemp(from.X, from.Y, from.Z),
                Vec3.NewTemp(to.X, to.Y, to.Z));
            if (hit == null)
                continue;
            var at = new Vector3d(hit.Location.X, hit.Location.Y, hit.Location.Z);
            double distance = (at - from).LengthSquared;
            if (distance >= reach)
                continue;
            nearest = entity;
            reach = distance;
            to = at;
        }

        return nearest;
    }

    private bool Touches(Entity owner, Vector3d motion)
    {
        return BoundingBox.Expand(motion.X, motion.Y, motion.Z).Grow(1.0).Intersects(owner.BoundingBox);
    }

    private static bool IsSameRide(Entity owner, Entity entity)
    {
        return owner == entity || owner.IsPassengerOfSameVehicle(entity);
    }

    private void HitEntity(Entity target, Vector3d at)
    {
        if (IsStuck || !target.IsAlive())
            return;
        Entity owner = GetOwner();
        (owner as LivingEntity)?.SetLastHurtMob(target);
        if (target is PotatoProjectileEntity && TickCount < SafeTicks && target.TickCount < SafeTicks)
            return;
        Pop(at);
        ProjectileType type = Kind;
        if (target is PotatoProjectileEntity other && other.Kind != type)
        {
            BrassAdvancements.CollidingPotatoes.AwardTo(owner as Player);
            BrassAdvancements.CollidingPotatoes.AwardTo(other.GetOwner() as Player);
        }

        if (target is WitherBoss boss && boss.IsPowered() || type.BeforeHit?.Strike(Ammo, target) == true)
            return;
        bool isEnderMan = target is EnderMan;
        int burning = target.RemainingFireTicks;
        if (IsOnFire() && !isEnderMan)
            target.SetSecondsOnFire(BurnSeconds);
        bool isServer = !Level.IsClientSide;
        if (isServer && !target.Hurt(DamageSource.CreateThrown(this, owner ?? this), type.Damage * _damageFactor))
        {
            target.RemainingFireTicks = burning;
            Remove();
            return;
        }

        if (isEnderMan)
            return;
        bool isSpent = type.OnHit?.Strike(Ammo, target) == true;
        if (isServer && !isSpent)
            Leave(type);
        if (target is not LivingEntity living)
        {
            PlayHit();
            Remove();
            return;
        }

        if (type.ReloadTicks < FastReload)
            living.InvulnerableTime = type.ReloadTicks + FastReload;
        if (isServer)
            Push(living, owner, type.Knockback + _extraKnockback);
        if (living != owner && (living is Player || living is IEnemy && !living.IsAlive()))
            BrassAdvancements.PotatoCannon.AwardTo(owner as Player);
        if (type.IsSticky && living.IsAlive())
            Stick(living);
        else
            Remove();
    }

    private void Push(LivingEntity target, Entity owner, float knockback)
    {
        Vector3d push = new Vector3d(Xd, 0.0, Zd).Normalize();
        if (knockback > 0.0f && push.LengthSquared > 0.0)
            target.Knockback(this, (float)(knockback * KnockbackShare), -push.X, -push.Z);
        if (owner is LivingEntity attacker)
        {
            EnchantmentHelper.DoPostHurtEffects(target, attacker);
            EnchantmentHelper.DoPostDamageEffects(attacker, target);
        }

        if (target != owner && target is Player && owner is Player shooter && !IsSilent())
            shooter.SendPacket(new ClientboundGameEventPacket(ClientboundGameEventPacket.SuccessfulArrowHit, 0.0f));
    }

    private void Stick(Entity target)
    {
        _stuckIn = target;
        _stuckAt = Position - new Vector3d(target.X, target.Y, target.Z);
        _stuckSpeed = 0.0;
        Motion = Vector3d.Zero;
    }

    private void HitBlock(HitResult wall, Vector3d at)
    {
        Pop(at);
        ProjectileType type = Kind;
        bool isSpent = type.OnBlock?.Strike(Level, wall.AsBlockPos, wall.Direction, at.Y) == true;
        if (!Level.IsClientSide && !isSpent)
            Leave(type);
        ProjectileUtil.OnHitBlock(this, wall);
        Remove();
    }

    private void Leave(ProjectileType type)
    {
        if (Random.NextDouble() <= RecoveryChance)
        {
            ItemInstance recovered = Ammo.Copy();
            recovered.SetCount(1);
            SpawnAtLocation(recovered, 0.0f);
        }
        else if (type.Dropped != null)
        {
            SpawnAtLocation(type.Dropped, 1);
        }
    }

    private void Pop(Vector3d at)
    {
        ItemInstance ammo = Ammo;
        if (!Level.IsClientSide)
            PlayHit();
        else if (!ammo.IsEmpty())
            for (int i = 0; i < Crumbs; i++)
                CannonEffects.ThrowCrumb(Level, ammo, at, Vector3d.Zero, CrumbSpeed);
    }

    private void PlayHit()
    {
        if (!Level.IsClientSide)
            CannonEffects.PlayHit(Level, new BlockPos(this));
    }
}
