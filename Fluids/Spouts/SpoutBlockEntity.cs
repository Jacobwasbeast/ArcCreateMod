using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Transfer;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ArcCreate.Belts;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Processing;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Fluids.Spouts;

public sealed class SpoutBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable, IGoggleInfo,
    IBeltProcessor, IFluidMachine
{
    private const string CellTag = "Tank";
    private const string TicksTag = "ProcessingTicks";
    private const string SplashTag = "Splash";
    private const int Idle = -1;
    private const int Cycle = 20;
    private const int Filled = 5;
    private const int StreamEnd = 8;
    private const int SplashDrops = 20;
    private const float SplashReach = 0.125f;
    private const double SplashDepth = 2.0 - 13.0 / 16.0;
    private const float StreamPace = -0.1f;
    private const float Volume = 0.75f;
    private const float LowPitch = 0.9f;
    private const float PitchSpread = 0.2f;
    private const float SoundRange = 16.0f;

    private readonly EasedLevel _shown = new();
    private readonly FilledFoods _foods = new();
    private bool _changed;
    private bool _isStarved;
    private bool _splashes;
    private bool _fillsBlock;

    public SpoutBlockEntity()
    {
        Cell = new FluidCell(FluidConstants.Bucket, OnFluidChanged);
    }

    public FluidCell Cell { get; }
    internal int Ticks { get; private set; } = Idle;

    public override ulong GetType() => CreateMod.SpoutType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new SpoutBlockEntity();
        Clone(copy);
        return copy;
    }

    internal float GetShown(float partialTicks) => _shown.Get(partialTicks);

    public bool Catch(ItemInstance stack)
    {
        _isStarved = false;
        return ItemFilling.CanFill(stack) && (Cell.IsEmpty || ItemFilling.GetAmount(stack, Cell.Resource) > 0);
    }

    public bool Hold(ItemInstance stack, List<ItemInstance> results)
    {
        if (Ticks != Idle && Ticks != Filled || _isStarved)
            return true;
        if (Cell.IsEmpty)
        {
            _isStarved = ItemFilling.CanFill(stack);
            return _isStarved;
        }

        long amount = ItemFilling.GetAmount(stack, Cell.Resource);
        if (amount == 0)
            return false;
        if (amount > Cell.Amount)
        {
            _isStarved = true;
            return true;
        }

        if (Ticks == Idle)
        {
            Start();
            return true;
        }

        ItemFilling.Fill(stack, Cell.Resource, Level.Random, results);
        CopperAdvancements.Spout.AwardTo(this);
        _foods.Add(this, results);
        Spend(amount);
        return true;
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
        {
            _shown.Tick();
            if (Ticks > Idle)
                Ticks--;
            if (Ticks >= StreamEnd && !Cell.IsEmpty)
                new FluidDrops(Cell.Resource).Add(Level, new Vec3(Pos.X + 0.5, Pos.Y, Pos.Z + 0.5), 0.0f, StreamPace,
                    0.0f);
            return;
        }

        if (Ticks == Idle && !Cell.IsEmpty && GetBlockAmount() > 0)
        {
            _fillsBlock = true;
            Start();
        }

        if (Ticks > Idle)
            Ticks--;
        if (Ticks == Filled && _fillsBlock)
            FillBlock();
        if (!_changed)
            return;
        _changed = false;
        Level.BlockEntityChanged(Pos, this);
        Level.UpdateNeighbourForOutputSignal(Pos, Level.GetBlockState(Pos).GetBlock());
        this.Sync();
        _splashes = false;
    }

    private void OnFluidChanged()
    {
        _changed = true;
        _isStarved = false;
    }

    private void Start()
    {
        Ticks = Cycle;
        _changed = true;
        Level.PlaySound(null, Pos, CreateMod.SpoutSound, SoundSource.Blocks, Volume,
            LowPitch + Level.Random.NextFloat() * PitchSpread, SoundRange);
    }

    private void Spend(long amount)
    {
        Cell.Set(Cell.Resource, Cell.Amount - amount);
        _splashes = true;
        OnFluidChanged();
    }

    private long GetBlockAmount()
    {
        BlockPos below = Pos.Below(2);
        BlockState state = Level.GetBlockState(below);
        long amount = SpoutTargets.Find(state.GetBlock())?.GetAmount(Level, below, state, Cell.Resource) ?? 0;
        return amount <= Cell.Amount ? amount : 0;
    }

    private void FillBlock()
    {
        _fillsBlock = false;
        long amount = Cell.IsEmpty ? 0 : GetBlockAmount();
        if (amount == 0)
            return;
        BlockPos below = Pos.Below(2);
        BlockState state = Level.GetBlockState(below);
        SpoutTargets.Find(state.GetBlock()).Fill(Level, below, state);
        Spend(amount);
    }

    private void Splash(FluidVariant fluid)
    {
        Random random = Level.Random;
        var drops = new FluidDrops(fluid);
        var at = new Vec3(Pos.X + 0.5, Pos.Y + 0.5 - SplashDepth, Pos.Z + 0.5);
        for (int i = 0; i < SplashDrops; i++)
            drops.Add(Level, at, Scatter(random), System.Math.Abs(Scatter(random)), Scatter(random));
    }

    private static float Scatter(Random random) => (random.NextFloat() - 0.5f) * 2.0f * SplashReach;

    void IGoggleInfo.AddGoggleInfo(InfoText text) => FluidInfo.Add(text, Cell);

    public void FromClientTag(CompoundTag tag)
    {
        FluidVariant last = Cell.Resource;
        Read(tag);
        _shown.Aim(Cell.Fill);
        if (tag.GetBoolean(SplashTag) && !last.IsBlank)
            Splash(last);
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        tag.PutBoolean(SplashTag, _splashes);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _foods.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        _foods.Save(tag);
        Write(tag);
        return tag;
    }

    private void Read(CompoundTag tag)
    {
        Cell.Load(tag.GetCompound(CellTag));
        Ticks = tag.GetInt(TicksTag);
    }

    private void Write(CompoundTag tag)
    {
        tag.Put(CellTag, Cell.Save());
        tag.PutInt(TicksTag, Ticks);
    }
}
