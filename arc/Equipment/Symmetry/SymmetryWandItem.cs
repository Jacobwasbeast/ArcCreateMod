using System;
using ArcCreate.Settings;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Symmetry;

public sealed class SymmetryWandItem : Item
{
    private const int Pause = 5;

    public SymmetryWandItem()
    {
        SetMaxStackSize(1);
    }

    internal static event Action<Player, InteractionHand> Opening;

    internal static Item Wand { get; private set; }

    internal static void Register()
    {
        Wand = CreateRegistry.AddItem("wand_of_symmetry", new SymmetryWandItem());
        MirroredBuilding.Register();
        SymmetryChannel.Register();
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (simulate)
            return InteractionResult.Success;
        player.Field0x738.AddCooldown(this, Pause);
        if (player.IsSneaking())
            Open(player, level, hand);
        else if (!level.IsClientSide && hand == InteractionHand.MainHand)
            Place(player, player.GetItemInHand(hand), pos.Relative(direction));
        return InteractionResult.Success;
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance wand = player.GetItemInHand(hand);
        if (player.IsSneaking())
        {
            player.Field0x738.AddCooldown(this, Pause);
            Open(player, level, hand);
        }
        else if (!level.IsClientSide && PlacedMirror.Of(wand) is { } mirror)
            (mirror with { IsEnabled = false }).Save(wand);

        return new InteractionResultHolder(InteractionResult.Success, wand);
    }

    internal static void Configure(Player player, InteractionHand hand, MirrorKind kind, int orientation)
    {
        ItemInstance wand = player.GetItemInHand(hand);
        if (wand.GetItem() != Wand || !SettingRights.MayChange(player))
            return;
        PlacedMirror old = PlacedMirror.Of(wand) ?? default;
        new PlacedMirror(kind, PlacedMirror.Clamp(kind, orientation), old.Pos, old.IsEnabled).Save(wand);
    }

    private static void Open(Player player, Level level, InteractionHand hand)
    {
        if (level.IsClientSide)
            Opening?.Invoke(player, hand);
    }

    private static void Place(Player player, ItemInstance wand, BlockPos pos)
    {
        MirrorKind kind = PlacedMirror.Of(wand)?.Kind ?? MirrorKind.Plane;
        new PlacedMirror(kind, kind.GetAlignment(player), pos, true).Save(wand);
    }
}
