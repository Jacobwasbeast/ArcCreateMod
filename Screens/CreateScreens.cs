using Arc.Api.Client.Hints;
using Arc.Api.Client.Screen;
using Arc.Api.Util;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Elevators;
using ArcCreate.Equipment.Blueprints;
using ArcCreate.Equipment.Clipboards;
using ArcCreate.Equipment.Symmetry;
using ArcCreate.Equipment.Worldshaping;
using ArcCreate.Logistics.Ejectors;
using ArcCreate.Logistics.Filters;
using ArcCreate.Redstone.Detectors;
using ArcCreate.Redstone.DisplayLinks;
using ArcCreate.Rendering.Equipment;
using ArcCreate.Screens.Clipboards;
using ArcCreate.Screens.Filters;
using ArcCreate.Screens.Packages;
using ArcCreate.Sequencing;
using ArcCreate.Settings;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

internal static class CreateScreens
{
    private const string ChangePrompt = "tooltip.arccreate.change";
    private const string AmountPrompt = "tooltip.arccreate.set_amount";
    private const string TargetPrompt = "tooltip.arccreate.set_target";
    private const string FilterPrompt = "tooltip.arccreate.set_filter";

    private static ClientScreenType s_number;
    private static ClientScreenType s_sequence;
    private static ClientScreenType s_step;
    private static ClientScreenType s_threshold;
    private static ClientScreenType s_floor;
    private static ClientScreenType s_floorChoice;
    private static ClientScreenType s_displayLink;
    private static ClientScreenType s_symmetry;
    private static ClientScreenType s_worldshaper;
    private static ClientScreenType s_toolbelt;
    private static ClientScreenType s_clipboard;

    internal static int NumberId => s_number.SceneId;
    internal static int SequenceId => s_sequence.SceneId;
    internal static int StepId => s_step.SceneId;
    internal static int ThresholdId => s_threshold.SceneId;
    internal static int FloorId => s_floor.SceneId;
    internal static int FloorChoiceId => s_floorChoice.SceneId;
    internal static int DisplayLinkId => s_displayLink.SceneId;
    internal static int SymmetryId => s_symmetry.SceneId;
    internal static int WorldshaperId => s_worldshaper.SceneId;
    internal static int ToolbeltId => s_toolbelt.SceneId;
    internal static int ClipboardId => s_clipboard.SceneId;

    internal static void Register()
    {
        s_number = ClientScreenType.Register(new Identifier(CreateMod.Id, "number"),
            (pad, data, layer) => new NumberScene(pad, layer, (NumberRequest)data));
        s_sequence = ClientScreenType.Register(new Identifier(CreateMod.Id, "sequence"),
            (pad, data, layer) => new SequenceScene(pad, layer, (SequenceRequest)data));
        s_step = ClientScreenType.Register(new Identifier(CreateMod.Id, "sequence_step"),
            (pad, data, layer) => new StepScene(pad, layer, (StepRequest)data));
        s_threshold = ClientScreenType.Register(new Identifier(CreateMod.Id, "threshold"),
            (pad, data, layer) => new ThresholdScene(pad, layer, (ThresholdRequest)data));
        s_floor = ClientScreenType.Register(new Identifier(CreateMod.Id, "elevator_floor"),
            (pad, data, layer) => new FloorScene(pad, layer, (FloorRequest)data));
        s_floorChoice = ClientScreenType.Register(new Identifier(CreateMod.Id, "elevator_floor_choice"),
            (pad, data, layer) => new FloorChoiceScene(pad, layer, (FloorChoiceRequest)data));
        ElevatorPackets.Opening += OpenFloor;
        FloorTask.Choosing += OpenFloorChoice;
        s_displayLink = ClientScreenType.Register(new Identifier(CreateMod.Id, "display_link"),
            (pad, data, layer) => new DisplayLinkScene(pad, layer, (DisplayLinkRequest)data));
        s_symmetry = ClientScreenType.Register(new Identifier(CreateMod.Id, "symmetry_wand"),
            (pad, data, layer) => new SymmetryScene(pad, layer, (SymmetryRequest)data));
        s_worldshaper = ClientScreenType.Register(new Identifier(CreateMod.Id, "worldshaper"),
            (pad, data, layer) => new WorldshaperScene(pad, layer, (WorldshaperRequest)data));
        s_toolbelt = ClientScreenType.Register(new Identifier(CreateMod.Id, "toolbelt"),
            (pad, data, layer) => new ToolbeltScene(pad, layer, (ToolbeltRequest)data));
        s_clipboard = ClientScreenType.Register(new Identifier(CreateMod.Id, "clipboard"),
            (pad, data, layer) => new ClipboardScene(pad, layer, (ClipboardRequest)data));
        ToolbeltKey.Register();
        ToolbeltButton.Register();
        BlockNumbers.Opening += OpenNumber;
        SequencedGearshiftBlock.Opening += OpenSequence;
        ThresholdChannel.Opening += OpenThreshold;
        DisplayLinkChannel.Opening += OpenDisplayLink;
        DisplayLinkItem.Answered += ShowAnswer;
        SymmetryWandItem.Opening += OpenSymmetry;
        WorldshaperItem.Opening += OpenWorldshaper;
        ClipboardItem.Opening += OpenClipboard;
        ClipboardBlock.Opening += OpenClipboard;
        ButtonPromptCallback.Event.Register(ShowPrompt);
        ClipboardPrompts.Register();
        ScreenRegistry.Register(CreateFilters.ListMenuType,
            (handler, inventory, title) => new ListFilterScreen(handler, inventory, title));
        ScreenRegistry.Register(CreateFilters.AttributeMenuType,
            (handler, inventory, title) => new AttributeFilterScreen(handler, inventory, title));
        ScreenRegistry.Register(CreateFilters.PackageMenuType,
            (handler, inventory, title) => new PackageFilterScreen(handler, inventory, title));
        ScreenRegistry.Register(CreateBlueprints.MenuType,
            (handler, inventory, title) => new BlueprintScreen(handler, inventory, title));
    }

    private static void OpenNumber(Player player, BlockPos pos)
    {
        if (player is LocalPlayer local && player.Level.GetBlockEntity(pos) is INumbered numbered)
            s_number.Open(local.UserIndex, new NumberRequest(pos, numbered.Number.Range, numbered.Number.Value,
                numbered is INumberedGroup));
    }

    internal static void OpenToolbelt(int pad, ToolbeltRequest request) => s_toolbelt.Open(pad, request);

    internal static void OpenStep(int pad, StepRequest request) => s_step.Open(pad, request);

    private static void OpenSequence(Player player, BlockPos pos)
    {
        if (player is LocalPlayer local &&
            player.Level.GetBlockEntity(pos) is SequencedGearshiftBlockEntity sequencer)
            s_sequence.Open(local.UserIndex, new SequenceRequest(pos, new Sequence(sequencer.Sequence)));
    }

    private static void OpenThreshold(Player player, BlockPos pos)
    {
        if (player is LocalPlayer local && player.Level.GetBlockEntity(pos) is ThresholdSwitchBlockEntity)
            s_threshold.Open(local.UserIndex, new ThresholdRequest(pos));
    }

    private static void OpenFloor(Player player, BlockPos pos)
    {
        if (player is LocalPlayer local && player.Level.GetBlockEntity(pos) is ElevatorContactBlockEntity contact)
            s_floor.Open(local.UserIndex,
                new FloorRequest(pos, contact.ShortName, contact.LongName, contact.Doors));
    }

    private static void OpenFloorChoice(Player player, ContraptionEntity entity)
    {
        if (player is LocalPlayer local && entity.Contraption is ElevatorContraption cabin)
            s_floorChoice.Open(local.UserIndex, new FloorChoiceRequest(entity, cabin));
    }

    private static void OpenDisplayLink(Player player, BlockPos pos)
    {
        if (player is not LocalPlayer local || player.Level.GetBlockEntity(pos) is not DisplayLinkBlockEntity link)
            return;
        if (link.HasTarget)
            s_displayLink.Open(local.UserIndex, new DisplayLinkRequest(pos));
        else
            ShowAnswer(player, "create.display_link.invalid");
    }

    private static void OpenSymmetry(Player player, InteractionHand hand)
    {
        if (player is not LocalPlayer local)
            return;
        ItemInstance wand = player.GetItemInHand(hand);
        PlacedMirror? mirror = PlacedMirror.Of(wand);
        s_symmetry.Open(local.UserIndex, new SymmetryRequest(hand, wand.GetHoverName(),
            mirror?.Kind ?? MirrorKind.Plane, mirror?.Orientation ?? 0));
    }

    private static void OpenWorldshaper(Player player, InteractionHand hand)
    {
        if (player is not LocalPlayer local)
            return;
        ItemInstance shaper = player.GetItemInHand(hand);
        s_worldshaper.Open(local.UserIndex, new WorldshaperRequest(hand, shaper.GetHoverName(),
            WorldshaperRenderer.GetIcon(shaper), ShaperSettings.Of(shaper) ?? ShaperSettings.Start));
    }

    private static void OpenClipboard(Player player, ItemInstance clipboard)
    {
        if (player is LocalPlayer local)
            s_clipboard.Open(local.UserIndex,
                new ClipboardRequest(ClipboardContent.Of(clipboard), player.Inventory.Selected, null));
    }

    private static void OpenClipboard(Player player, BlockPos pos)
    {
        if (player is LocalPlayer local && player.Level.GetBlockEntity(pos) is ClipboardBlockEntity clipboard)
            s_clipboard.Open(local.UserIndex,
                new ClipboardRequest(clipboard.Content == null ? null : ClipboardContent.Load(clipboard.Content.Save()),
                    player.Inventory.Selected, pos));
    }

    private static void ShowAnswer(Player player, string key)
    {
        if (player is LocalPlayer { UserIndex: >= 0 } local)
            Minecraft.GetInstance().Gui.AddMessage(L10N.GetString(key), local.UserIndex, false, false, false, true);
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        Player player = prompts.GetPlayer();
        HitResult hit = Minecraft.GetInstance().HitResult;
        if (player.IsSneaking() && EjectorItem.IsHeldBy(player) && prompts.GetTargetBlock() != null)
            prompts.SetUse(TargetPrompt);
        else if (BlockNumbers.FindOpened(player, player.Level, InteractionHand.MainHand, hit) is { } numbered)
            prompts.SetUse(numbered is INumberedFilter ? AmountPrompt : ChangePrompt);
        else if (BlockFilters.FindOpened(player, player.Level, InteractionHand.MainHand, hit) != null)
            prompts.SetUse(FilterPrompt);
        else if (!player.IsSneaking() && prompts.GetTargetBlock()?.GetBlock() is SequencedGearshiftBlock block &&
                 block.OpensFor(player, prompts.GetTargetBlock(), hit.Direction))
            prompts.SetUse(ChangePrompt);
    }
}
