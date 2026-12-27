using System;
using ArcCreate.Schematics.Requirements;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Glue;

public sealed class SuperGlueEntity : Entity, IPrintableEntity
{
    private const string SizeTag = "Size";
    private const int SizeBits = 8;
    private const int SizeMask = 0xFF;
    private const int SmallestSize = 0x010101;

    private static EntityDataAccessor<int> s_size;

    public SuperGlueEntity(Level level) : base(level, true)
    {
        NoPhysics = true;
        BlocksSpawning = false;
        FjDerivedCtorCalls();
    }

    internal SuperGlueEntity(Level level, BlockPos from, BlockPos to) : this(level)
    {
        BlockPos size = to - from;
        EntityData.Set(s_size, Pack(size.X + 1, size.Y + 1, size.Z + 1), true);
        SetPos(from.X + SizeX / 2.0, from.Y, from.Z + SizeZ / 2.0);
    }

    internal BlockPos From => new(X - SizeX / 2.0 + 0.5, Y + 0.5, Z - SizeZ / 2.0 + 0.5);
    internal BlockPos To => From.Offset(SizeX - 1, SizeY - 1, SizeZ - 1);
    private int Packed => EntityData.Get(s_size);
    private int SizeX => Packed & SizeMask;
    private int SizeY => Packed >> SizeBits & SizeMask;
    private int SizeZ => Packed >> SizeBits * 2;

    internal static void DefineData()
    {
        s_size = SynchedEntityData.DefineId(CreateGlue.EntityType.GetGameType(), EntityType.Entity,
            EntityDataSerializers.Int);
    }

    internal SuperGlueEntity Crop(BoundingBox area)
    {
        BlockPos from = From;
        BlockPos to = To;
        return new SuperGlueEntity(Level,
            new BlockPos(Math.Max(from.X, area.X0), Math.Max(from.Y, area.Y0), Math.Max(from.Z, area.Z0)),
            new BlockPos(Math.Min(to.X, area.X1), Math.Min(to.Y, area.Y1), Math.Min(to.Z, area.Z1)));
    }

    internal bool Holds(BlockPos pos)
    {
        BlockPos from = From;
        return pos.X >= from.X && pos.X < from.X + SizeX && pos.Y >= from.Y && pos.Y < from.Y + SizeY &&
               pos.Z >= from.Z && pos.Z < from.Z + SizeZ;
    }

    public override ulong GetType() => CreateGlue.EntityType.GetGameType();

    public override int GetPistonPushReaction() => (int)PistonPushReaction.Ignore;

    public override void DefineSynchedData() => EntityData.Define(s_size, SmallestSize);

    public override void SetPos(double x, double y, double z)
    {
        base.SetPos(x, y, z);
        SpreadBox();
    }

    public override void OnSyncedDataUpdated(EntityDataAccessorBase accessor)
    {
        base.OnSyncedDataUpdated(accessor);
        if (accessor.Id == s_size.Id)
            SpreadBox();
    }

    public override void Tick()
    {
    }

    public override bool Hurt(DamageSource source, float damage) => false;

    public override bool IgnoreExplosion() => true;

    public override bool IsPickable() => false;

    public override bool IsPushable(Entity entity) => false;

    public override bool IsIgnoringBlockTriggers() => true;

    public override void Move(MoverType type, double x, double y, double z, bool pushedByPiston)
    {
        if (!Level.IsClientSide && x * x + y * y + z * z > 0.0)
            Remove();
    }

    public override void ThunderHit(LightningBolt lightningBolt)
    {
    }

    public override void AddAdditonalSaveData(CompoundTag tag) => tag.PutInt(SizeTag, Packed);

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        EntityData.Set(s_size, tag.GetInt(SizeTag), true);
        SpreadBox();
    }

    public override float Rotate(Rotation rotation)
    {
        if (rotation == Rotation.Clockwise90 || rotation == Rotation.Counterclockwise90)
            EntityData.Set(s_size, Pack(SizeZ, SizeY, SizeX), true);
        return base.Rotate(rotation);
    }

    ItemRequirement IPrintableEntity.GetCost()
    {
        return new ItemRequirement(StackRequirement.WornBy(CreateGlue.Glue));
    }

    private void SpreadBox()
    {
        double halfX = SizeX / 2.0;
        double halfZ = SizeZ / 2.0;
        SetBoundingBox(AABB.NewTemp(X - halfX, Y, Z - halfZ, X + halfX, Y + SizeY, Z + halfZ));
    }

    private static int Pack(int x, int y, int z)
    {
        return Math.Min(x, SizeMask) | Math.Min(y, SizeMask) << SizeBits | Math.Min(z, SizeMask) << SizeBits * 2;
    }
}
