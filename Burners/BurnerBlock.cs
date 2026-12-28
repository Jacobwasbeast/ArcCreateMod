using System;
using System.Collections.Generic;
using ArcCreate.Equipment.Goggles;
using ArcCreate.Fans.Treatments;
using ArcCreate.Machines;
using ArcCreate.Steam;
using ArcCreate.Stock.Tickers;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Burners;

public sealed class BurnerBlock : CageBlock, IEntityBlock, IAirCatalyst, IBoilerHeater
{
    private const int DimLight = 8;
    private const int FullLight = 15;
    private const int BoilerHeatPerBurner = 1;
    private const int SeethingBoilerHeat = 2;

    public BurnerBlock()
    {
        BlockEntity = true;
        StoresAllStates = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(Heat, HeatLevel.None));
    }

    internal static DirectionProperty Facing => HorizontalDirectionalBlock.FacingProperty;

    internal static EnumProperty<HeatLevel> Heat { get; } = new("blaze", typeof(HeatLevel),
        new HashSet<HeatLevel>(HeatLevel.All));

    internal static HeatLevel HeatOf(BlockState state)
    {
        return state.GetBlock() is BurnerBlock ? state.GetValue(Heat) : HeatLevel.None;
    }

    public AirCatalyst GetCatalyst(BlockState state)
    {
        HeatLevel heat = HeatOf(state);
        if (heat == HeatLevel.None)
            return AirCatalyst.None;
        return heat == HeatLevel.Smouldering ? AirCatalyst.Smoking : AirCatalyst.Blasting;
    }

    public int GetBoilerHeat(BlockState state)
    {
        HeatLevel heat = HeatOf(state);
        if (heat == HeatLevel.None)
            return BoilerHeat.None;
        if (heat == HeatLevel.Seething)
            return SeethingBoilerHeat;
        return heat.IsAtLeast(HeatLevel.Fading) ? BoilerHeatPerBurner : BoilerHeat.Passive;
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateMod.BurnerType.Instantiate();

    public override int GetLightEmission(BlockState state)
    {
        HeatLevel heat = HeatOf(state);
        if (heat == HeatLevel.None)
            return 0;
        return heat == HeatLevel.Smouldering ? DimLight : FullLight;
    }

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return Math.Max(0, HeatOf(state).Index - 1);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Facing, placer.GetDirection().GetOpposite())
            .SetValue(Heat, HeatLevel.All[auxValue]);
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        TellUser(level, pos);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
        TellUser(level, pos);
    }

    internal static void TellUser(Level level, BlockPos pos)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos.Above()) is IHeatUser user)
            user.OnHeatChanged();
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        ItemInstance held = player.GetMainHandItem();
        if (HeatOf(state) != HeatLevel.None && level.GetBlockEntity(pos) is BurnerBlockEntity burner &&
            (burner.HasGoggles ? held.IsEmpty() : held.GetItem() == GogglesItem.Goggles))
            return true;
        if (StockKeepers.FindTicker(level, pos) != null)
            return true;
        if (held.IsEmpty())
            return false;
        if (HeatOf(state) == HeatLevel.None)
            return held.GetItem() is FlintAndSteelItem;
        return held.GetItem() == CreateMod.CreativeCake || BurnerFuels.Find(held, out _) != BurnerFuel.None;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        var burner = level.GetBlockEntity(pos) as BurnerBlockEntity;
        bool isLit = HeatOf(state) != HeatLevel.None && burner != null;
        if (isLit && held.GetItem() == GogglesItem.Goggles && burner.Wear(true))
            return true;
        if (StockKeepers.FindTicker(level, pos) is { } ticker)
        {
            StockKeepers.Serve(player, level, ticker);
            return true;
        }

        if (held.IsEmpty())
            return isLit && burner.Wear(false);
        if (HeatOf(state) == HeatLevel.None)
            return Light(level, pos, player, held);
        if (burner == null)
            return false;
        if (held.GetItem() == CreateMod.CreativeCake)
        {
            burner.CycleHeat();
            return true;
        }

        if (!burner.AddFuel(held))
            return false;
        if (!level.IsClientSide && !player.Abilities.Instabuild)
            Consume(level, player, held);
        return true;
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (HeatOf(state) != HeatLevel.None)
            Crackle(level, pos, random, 0.5f, 1.0f);
    }

    protected override Item ItemFor(BlockState state)
    {
        return HeatOf(state) == HeatLevel.None ? CreateMod.EmptyBurner : CreateMod.Burner;
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return state.SetValue(Facing, mirror.Apply(state.GetValue(Facing)));
    }

    public override BlockState GetBlockState(int data)
    {
        return DefaultBlockState.SetValue(Facing, Direction.From2DDataValue(data));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Facing).Data2D;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Heat, Facing }, 2);
    }

    private static bool Light(Level level, BlockPos pos, Player player, ItemInstance held)
    {
        if (held.GetItem() is not FlintAndSteelItem)
            return false;
        level.PlaySound(player, pos, SoundEvents.FlintandsteelUse, SoundSource.Blocks, 1.0f,
            level.Random.NextFloat() * 0.4f + 0.8f, SoundRange);
        if (level.IsClientSide)
            return true;
        held.HurtAndBreak(1, player);
        level.SetBlock(pos, CreateMod.LitBurner.DefaultBlockState, UpdateAll, false);
        return true;
    }

    private static void Consume(Level level, Player player, ItemInstance held)
    {
        Item remainder = held.GetItem().CraftingRemainingItem;
        held.Shrink(1);
        if (remainder != null)
            MachineItems.Give(player, level, new ItemInstance(remainder));
    }
}
