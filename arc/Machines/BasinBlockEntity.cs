using System;
using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Transfer;
using Arc.Api.Util;
using ArcCreate.Belts;
using ArcCreate.Burners;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Logistics.Funnels;
using ArcCreate.Packages.Orders;
using ArcCreate.Packages.Packagers;
using ArcCreate.Processing;
using ArcCreate.Worlds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Machines;

public sealed class BasinBlockEntity : BlockEntity, IFiltered, ITickable, IGoggleInfo, IMachine, IBeltTarget, IHeatUser,
    IUnpackTarget
{
    internal const string InventoryTag = "Inventory";
    private const string FluidsTag = "Fluids";
    private const string SpillTag = "Spill";
    private const string FluidSpillTag = "FluidSpill";
    private const string FilterTag = "Filter";
    private const float SlotHeight = 12.0f;
    private const float SlotDepth = 16.05f;
    private const int SpoutInterval = 10;
    private const float StirSpeed = 20.0f;
    private const float StirEase = 0.1f;
    private const float FullTurn = 360.0f;

    private readonly BasinInventory _inventory;
    private readonly IStorage<ItemVariant> _intake;
    private readonly int[] _used;
    private readonly List<ItemInstance> _spill = new();
    private readonly List<FluidResult> _fluidSpill = new();
    private readonly List<ItemInstance> _made = new();
    private bool _changed = true;
    private int _untilSpout;
    private float _turnSpeed;
    private float _lastTurn;
    private float _turn;

    public BasinBlockEntity()
    {
        _inventory = new BasinInventory(() => _changed = true);
        _used = new int[_inventory.Size];
        _intake = InventoryStorage.Of(new BasinIntake(_inventory));
        Fluids = new BasinFluids(() => _changed = true);
    }

    IStorage<ItemVariant> IUnpackTarget.FindIntake(PackageOrder order) => _intake;

    void IUnpackTarget.FinishUnpacking(PackageOrder order)
    {
    }

    public MachineInventory Inventory => _inventory;
    internal BasinFluids Fluids { get; }
    internal ItemFilter Filter { get; } = new(FilterTag);
    internal bool IsEmpty => _inventory.IsEmpty() && Fluids.IsEmpty;
    internal bool IsClear => _spill.Count == 0 && _fluidSpill.Count == 0;
    internal bool Stirred { get; set; }

    private HeatLevel Heat => BurnerBlock.HeatOf(Level.GetBlockState(Pos.Below()));
    private BlockState State => Level.GetBlockState(Pos);
    private BasinMachineBlockEntity Operator => Level.GetBlockEntity(Pos.Above(2)) as BasinMachineBlockEntity;

    public override ulong GetType() => CreateMod.BasinType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new BasinBlockEntity();
        Clone(copy);
        return copy;
    }

    internal float GetTurn(float partialTicks) => _lastTurn + (_turn - _lastTurn) * partialTicks;

    public override void Tick()
    {
        if (Level.IsClientSide)
        {
            Stir();
            Fluids.Tick();
            return;
        }

        if (_untilSpout-- <= 0)
        {
            _untilSpout = SpoutInterval;
            AimSpout();
        }

        if (!IsClear)
            Pour();
        if (!_changed)
            return;
        _changed = false;
        Operator?.ScheduleCheck();
        Level.BlockEntityChanged(Pos, this);
        Level.UpdateNeighbourForOutputSignal(Pos, State.GetBlock());
        this.Sync();
    }

    public void OnHeatChanged() => Operator?.ScheduleCheck();

    public bool CarriesFunnels => false;

    public bool AcceptsFrom(Direction movement) => true;

    public bool CanReceive(Direction movement) => true;

    public int CountRoom(ItemInstance stack, Direction movement) => _inventory.CountRoom(stack);

    public void Receive(BeltItem item, Direction movement) => _inventory.Insert(item.Stack);

    FilterSlot? IFiltered.FindFilterSlot(Direction side)
    {
        return side.Axis == DirectionAxis.Y ? null : new FilterSlot(side, SlotHeight, SlotDepth, 0.0f);
    }

    ItemFilter IFiltered.FindFilter(Direction side) => Filter;

    void IFiltered.OnFilterChanged() => _changed = true;

    internal bool CanMake(ProcessingRecipe recipe)
    {
        if (!IsWanted(recipe) || !Heat.IsAtLeast(recipe.MinimumHeat) || !Reserve(recipe) || !HasRoom(recipe))
            return false;
        using Transaction transaction = Transaction.OpenOuter();
        return Fluids.Exchange(recipe, FindTargetFluids() == null, transaction);
    }

    internal bool Make(ProcessingRecipe recipe)
    {
        if (!CanMake(recipe))
            return false;
        using (Transaction transaction = Transaction.OpenOuter())
        {
            bool keepsFluids = FindTargetFluids() == null;
            Fluids.Exchange(recipe, keepsFluids, transaction);
            if (!keepsFluids)
                _fluidSpill.AddRange(recipe.FluidResults);
            transaction.Commit();
        }

        for (int slot = 0; slot < _used.Length; slot++)
            for (int i = 0; i < _used[slot]; i++)
            {
                Item remainder = _inventory.RemoveItem((uint)slot, 1).GetItem().CraftingRemainingItem;
                if (remainder != null)
                    _made.Add(new ItemInstance(remainder));
            }

        foreach (ProcessingResult result in recipe.Results)
            _made.Add(result.Roll(Level.Random));
        bool pours = IsPouring();
        foreach (ItemInstance stack in _made)
        {
            if (stack.IsEmpty())
                continue;
            if (!pours)
                _inventory.AddResult(stack);
            if (!stack.IsEmpty())
                _spill.Add(stack);
        }

        _made.Clear();
        _changed = true;
        return true;
    }

    internal bool Empty(Player player)
    {
        Action<ItemInstance> give = stack => MachineItems.Give(player, Level, stack);
        bool results = _inventory.TakeResults(give);
        bool inputs = _inventory.TakeInputs(give);
        Operator?.LoseBasin();
        return results || inputs;
    }

    internal void Dismantle()
    {
        Operator?.LoseBasin();
        Filter.Drop(Level, Pos);
        MachineItems.DropContents(Level, Pos);
        DropSpill();
    }

    private bool IsWanted(ProcessingRecipe recipe)
    {
        return recipe.Results.Count == 0 && recipe.FluidResults.Count > 0
            ? Filter.Accepts(recipe.FluidResults[0].Fluid)
            : Filter.Accepts(recipe.Results[0].Largest);
    }

    private bool Reserve(ProcessingRecipe recipe)
    {
        Array.Clear(_used);
        foreach (ItemIngredient ingredient in recipe.Ingredients)
            if (!Reserve(ingredient))
                return false;
        return true;
    }

    private bool Reserve(ItemIngredient ingredient)
    {
        for (int slot = 0; slot < _used.Length; slot++)
        {
            ItemInstance stack = _inventory.GetItem((uint)slot);
            if (stack.GetCount() <= _used[slot] || !ingredient.Matches(stack))
                continue;
            _used[slot]++;
            return true;
        }

        return false;
    }

    private bool HasRoom(ProcessingRecipe recipe)
    {
        if (IsPouring())
            return Target != null;
        foreach (ProcessingResult result in recipe.Results)
            if (!_inventory.HasRoomForResult(result.Largest))
                return false;
        return true;
    }

    private bool IsPouring() => State.GetValue(BasinBlock.Facing) != Direction.Down;

    private IBeltTarget Target => FindTarget(State.GetValue(BasinBlock.Facing));

    private IBeltTarget FindTarget(Direction side) => Level.GetBlockEntity(Pos.Relative(side).Below()) as IBeltTarget;

    private IStorage<FluidVariant> FindTargetFluids()
    {
        Direction side = State.GetValue(BasinBlock.Facing);
        return side == Direction.Down
            ? null
            : FluidStorage.Sided.Find(Level, Pos.Relative(side).Below(), side.GetOpposite());
    }

    private bool IsOpen(BlockPos pos, Direction side)
    {
        return BaseFunnelBlock.FindFacing(Level.GetBlockState(pos)) is { } facing
            ? facing != side
            : !Collision.Exists(Level, pos);
    }

    private void AimSpout()
    {
        Direction aimed = Direction.Down;
        foreach (Direction side in Direction.Values)
            if (side.Axis != DirectionAxis.Y && FindTarget(side) != null && IsOpen(Pos.Relative(side), side))
                aimed = side;
        BlockState state = State;
        if (state.GetValue(BasinBlock.Facing) == aimed)
            return;
        Level.SetBlock(Pos, state.SetValue(BasinBlock.Facing, aimed), Block.UpdateAll, false);
        if (aimed != Direction.Down)
            _inventory.TakeResults(_spill.Add);
        _changed = true;
    }

    private void Pour()
    {
        if (!IsPouring())
        {
            DropSpill();
            _fluidSpill.Clear();
            _changed = true;
            return;
        }

        PourFluids();
        Direction side = State.GetValue(BasinBlock.Facing);
        if (Target is not { } target)
            return;
        for (int i = _spill.Count - 1; i >= 0; i--)
        {
            if (!target.CanReceive(side))
                return;
            int before = _spill[i].GetCount();
            var poured = new BeltItem(_spill[i], Level.Random);
            target.Receive(poured, side);
            _spill[i] = poured.Stack;
            _changed |= before != _spill[i].GetCount();
            if (_spill[i].IsEmpty())
                _spill.RemoveAt(i);
        }
    }

    private void PourFluids()
    {
        if (_fluidSpill.Count == 0 || FindTargetFluids() is not { } target)
            return;
        for (int i = _fluidSpill.Count - 1; i >= 0; i--)
        {
            FluidResult poured = _fluidSpill[i];
            using Transaction transaction = Transaction.OpenOuter();
            if (target.Insert(poured.Fluid, poured.Amount, transaction) != poured.Amount)
                continue;
            transaction.Commit();
            _fluidSpill.RemoveAt(i);
            _changed = true;
        }
    }

    private void DropSpill()
    {
        foreach (ItemInstance stack in _spill)
            Block.PopResource(Level, Pos, stack);
        _spill.Clear();
    }

    private void Stir()
    {
        _turnSpeed += ((Stirred ? StirSpeed : 0.0f) - _turnSpeed) * StirEase;
        Stirred = false;
        _lastTurn = _turn % FullTurn;
        _turn = _lastTurn + _turnSpeed;
    }

    void IGoggleInfo.AddGoggleInfo(InfoText text) => BasinInfo.Add(text, this);

    public void FromClientTag(CompoundTag tag)
    {
        _inventory.Load(tag.GetCompound(InventoryTag));
        Fluids.Load(tag.GetCompound(FluidsTag));
        Fluids.Show();
        Filter.Load(tag);
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        tag.Put(InventoryTag, _inventory.Save());
        tag.Put(FluidsTag, Fluids.Save());
        Filter.Save(tag);
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _inventory.Load(tag.GetCompound(InventoryTag));
        Fluids.Load(tag.GetCompound(FluidsTag));
        Filter.Load(tag);
        _spill.Clear();
        ListTag spill = tag.GetList(SpillTag, Tag.TagCompound);
        for (int i = 0; i < spill.Size(); i++)
            _spill.Add(new ItemInstance(spill.GetCompound(i)));
        _fluidSpill.Clear();
        ListTag fluidSpill = tag.GetList(FluidSpillTag, Tag.TagCompound);
        for (int i = 0; i < fluidSpill.Size(); i++)
            _fluidSpill.Add(FluidResult.Load(fluidSpill.GetCompound(i)));
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.Put(InventoryTag, _inventory.Save());
        tag.Put(FluidsTag, Fluids.Save());
        Filter.Save(tag);
        var spill = new ListTag();
        foreach (ItemInstance stack in _spill)
            spill.Add(stack.Save(new CompoundTag()));
        tag.Put(SpillTag, spill);
        var fluidSpill = new ListTag();
        foreach (FluidResult result in _fluidSpill)
            fluidSpill.Add(result.Save());
        tag.Put(FluidSpillTag, fluidSpill);
        return tag;
    }
}
