using System;
using ArcCreate.Advancements;
using ArcCreate.Belts;
using ArcCreate.Kinetics;
using ArcCreate.Soundscapes;
using ArcCreate.Processing;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcCreate.Machines;

public sealed class MillstoneBlockEntity : KineticBlockEntity, IMachine, IBeltTarget
{
    private const string TimerTag = "Timer";
    private const string InventoryTag = "Inventory";
    private const string GrindingTag = "Grinding";
    private const int Outputs = 9;
    private const int RetryDelay = 100;
    private const float SpeedPerStep = 16.0f;
    private const int MaxStep = 512;
    private const float GrindRadius = 0.5f;
    private const float GrindTurn = 25.0f * MathF.PI / 180.0f;
    private const float Scatter = 1.0f / 128.0f;

    private int _timer;
    private bool _changed;
    private ItemInstance _grinding = ItemInstance.Empty;

    public MillstoneBlockEntity()
    {
        Inventory = new MachineInventory("block.create.millstone", 1, Outputs,
            stack => ProcessingRecipes.Milling.Find(stack) != null, () => _changed = true);
    }

    public MachineInventory Inventory { get; }
    private int Step => Math.Clamp((int)Math.Abs(Speed / SpeedPerStep), 1, MaxStep);

    public override ulong GetType() => CreateMod.MillstoneType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new MillstoneBlockEntity();
        Clone(copy);
        return copy;
    }

    public bool CarriesFunnels => false;

    public bool AcceptsFrom(Direction movement) => true;

    public bool CanReceive(Direction movement) => true;

    public int CountRoom(ItemInstance stack, Direction movement) => Inventory.CountRoom(stack);

    public void Receive(BeltItem item, Direction movement) => Inventory.Insert(item.Stack);

    protected override void TickClient()
    {
        if (Speed == 0.0f || _grinding.IsEmpty())
            return;
        MachineNoise.Milling.Make(this, Speed);
        SpawnParticle();
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        if (Speed != 0.0f && !Inventory.HasFullOutput)
            Grind();
        if (!_changed)
            return;
        _changed = false;
        MarkUnsaved();
        if (_grinding.GetItem() == Inventory.GetItem(0).GetItem())
            return;
        _grinding = Inventory.GetItem(0).Copy();
        RequestSync();
    }

    private void Grind()
    {
        if (_timer > 0)
        {
            _timer -= Step;
            if (_timer <= 0)
                Finish();
            return;
        }

        ItemInstance input = Inventory.GetItem(0);
        if (!input.IsEmpty())
            _timer = ProcessingRecipes.Milling.Find(input)?.Duration ?? RetryDelay;
    }

    private void Finish()
    {
        ProcessingRecipe recipe = ProcessingRecipes.Milling.Find(Inventory.GetItem(0));
        if (recipe == null)
            return;
        Item remainder = Inventory.RemoveItem(0, 1).GetItem().CraftingRemainingItem;
        foreach (ProcessingResult result in recipe.Results)
            Inventory.AddResult(result.Roll(Level.Random));
        if (remainder != null)
            Inventory.AddResult(new ItemInstance(remainder));
        AndesiteAdvancements.Millstone.AwardTo(this);
    }

    private void SpawnParticle()
    {
        float angle = Level.Random.NextFloat() * MathF.Tau;
        float next = angle + (Speed > 0.0f ? GrindTurn : -GrindTurn);
        float x = MathF.Sin(angle) * GrindRadius;
        float z = MathF.Cos(angle) * GrindRadius;
        ItemCrumbs.Throw(Level, _grinding, new Vec3(Pos.X + 0.5 + x, Pos.Y + 0.5, Pos.Z + 0.5 + z),
            new Vec3(MathF.Sin(next) * GrindRadius - x + ItemCrumbs.Scatter(Level, Scatter),
                ItemCrumbs.Scatter(Level, Scatter),
                MathF.Cos(next) * GrindRadius - z + ItemCrumbs.Scatter(Level, Scatter)));
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        _grinding = tag.Contains(GrindingTag) ? new ItemInstance(tag.GetCompound(GrindingTag)) : ItemInstance.Empty;
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        if (!_grinding.IsEmpty())
            tag.Put(GrindingTag, _grinding.Save(new CompoundTag()));
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _timer = tag.GetInt(TimerTag);
        Inventory.Load(tag.GetCompound(InventoryTag));
        _grinding = Inventory.GetItem(0).Copy();
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutInt(TimerTag, _timer);
        tag.Put(InventoryTag, Inventory.Save());
        return tag;
    }
}
