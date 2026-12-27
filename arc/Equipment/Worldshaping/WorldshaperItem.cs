using System;
using System.Collections.Generic;
using Arc.Api.Event.Player;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Equipment.Gadgets;
using ArcCreate.Notices;
using ArcCreate.Settings;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Worldshaping;

public sealed class WorldshaperItem : Item, ISteadyTool
{
    private const double Range = 128.0;
    private const int Pause = 2;
    private const int MenuPause = 10;
    private const string NeedsShapeKey = "arccreate.worldshaper.needs_shape";
    private const string NeedsMaterialKey = "arccreate.worldshaper.needs_material";

    private static readonly Vector3d s_barrel = new(0.35, -0.1, 1.0);

    public WorldshaperItem()
    {
        SetMaxStackSize(1);
    }

    internal static event Action<Player, InteractionHand> Opening;

    internal static Item Shaper { get; private set; }

    internal static void Register()
    {
        Shaper = CreateRegistry.AddItem("handheld_worldshaper", new WorldshaperItem());
        ShaperChannel.Register();
        AttackBlockCallback.Event.Register((player, level, hand, pos, side) => Select(player, level, pos));
    }

    internal static ItemInstance FindActive(Player player)
    {
        ItemInstance main = player.GetMainHandItem();
        ItemInstance off = player.GetOffhandItem();
        bool isInOff = off.GetItem() == Shaper;
        if (main.GetItem() == Shaper && !(isInOff && GadgetUse.IsYielding(main)))
            return main;
        return isInOff ? off : null;
    }

    internal static HitResult FindTarget(Player player)
    {
        Vector3d eye = GadgetUse.GetEye(player);
        Vector3d end = eye + GadgetUse.GetLook(player) * Range;
        HitResult hit = player.Level.Clip(new Vec3(eye.X, eye.Y, eye.Z), new Vec3(end.X, end.Y, end.Z));
        return hit is { Type: HitResultType.Block } ? hit : null;
    }

    public override Rarity GetRarity(ItemInstance itemInstance) => Rarity.Epic;

    public override bool CanAttackBlock(BlockState state, Level level, BlockPos pos, Player player) => false;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (!player.IsSneaking())
            return InteractionResult.Pass;
        if (!simulate)
            Open(player, level, hand);
        return InteractionResult.Success;
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance shaper = player.GetItemInHand(hand);
        if (!player.IsSneaking())
            return new InteractionResultHolder(Shape(level, player, hand, shaper), shaper);
        Open(player, level, hand);
        return new InteractionResultHolder(InteractionResult.Success, shaper);
    }

    private static InteractionResult Shape(Level level, Player player, InteractionHand hand, ItemInstance shaper)
    {
        if (GadgetUse.ShouldYield(player, shaper, hand) || !player.Abilities.MayBuild)
            return InteractionResult.Fail;
        ShaperSettings settings = ShaperSettings.Of(shaper);
        string problem = FindProblem(shaper, settings);
        if (problem != null)
        {
            if (level.IsClientSide)
                return InteractionResult.Fail;
            EquipmentSounds.Deny(level, new BlockPos(player));
            PlayerNotice.Tell(player, problem);
            return InteractionResult.Fail;
        }

        HitResult hit = FindTarget(player);
        if (level.IsClientSide)
        {
            if (hit != null)
                GadgetUse.Fired?.Invoke(player, hand);
            return InteractionResult.Success;
        }

        GadgetUse.Cool(player, shaper, hand, Pause);
        if (hit == null)
            return InteractionResult.Success;
        Shape(level, hit, settings, ShaperMaterial.Of(shaper) ?? ShaperMaterial.Nothing);
        ShaperChannel.ShowBeam(player, hand, GadgetUse.GetBarrel(player, hand, s_barrel),
            new Vector3d(hit.Location.X, hit.Location.Y, hit.Location.Z));
        return InteractionResult.Success;
    }

    private static void Shape(Level level, HitResult hit, ShaperSettings settings, ShaperMaterial material)
    {
        BlockPos target = hit.AsBlockPos.Offset(settings.Brush.GetOffset(settings.Size, hit.Direction,
            settings.Placement));
        var positions = new List<BlockPos>();
        settings.Brush.AddPositions(level, target, hit.Direction, settings.Size, settings.Tool, positions);
        settings.Pattern.Thin(positions, level.Random);
        settings.Brush.Redirect(settings.Tool).Run(level, positions, hit.Direction, material);
    }

    private static string FindProblem(ItemInstance shaper, ShaperSettings settings)
    {
        if (settings == null)
            return NeedsShapeKey;
        return settings.Tool.NeedsMaterial && !ShaperMaterial.IsSet(shaper) ? NeedsMaterialKey : null;
    }

    private static InteractionResult Select(Player player, Level level, BlockPos pos)
    {
        ItemInstance shaper = player.GetMainHandItem();
        if (shaper.GetItem() != Shaper || player.IsSneaking() || !SettingRights.MayChange(player))
            return InteractionResult.Pass;
        if (!level.IsClientSide && ShaperMaterial.TrySelect(level, pos, shaper))
            EquipmentSounds.Confirm(level, new BlockPos(player));
        return InteractionResult.Success;
    }

    private static void Open(Player player, Level level, InteractionHand hand)
    {
        if (!level.IsClientSide)
            return;
        player.Field0x738.AddCooldown(Shaper, MenuPause);
        Opening?.Invoke(player, hand);
    }
}
