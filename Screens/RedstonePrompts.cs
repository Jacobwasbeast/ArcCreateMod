using Arc.Api.Client.Hints;
using ArcCreate.Contraptions.Elevators;
using ArcCreate.Redstone.Detectors;
using ArcCreate.Redstone.DisplayLinks;
using ArcCreate.Redstone.Links;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Screens;

internal static class RedstonePrompts
{
    private const string FrequencyPrompt = "tooltip.arccreate.set_frequency";
    private const string FilterPrompt = "tooltip.arccreate.set_filter";
    private const string ChangePrompt = "tooltip.arccreate.change";
    private const string TargetPrompt = "tooltip.arccreate.select_target";
    private const string ClearPrompt = "tooltip.arccreate.clear_target";
    private const string AttachPrompt = "tooltip.arccreate.place_link";
    private const string ModePrompt = "tooltip.arccreate.switch_mode";

    internal static void Register() => ButtonPromptCallback.Event.Register(ShowPrompt);

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        if (prompts.GetTargetBlock() is not { } state || prompts.GetHeldItem().GetItem() is WrenchItem)
            return;
        bool isSneaking = prompts.GetPlayer().IsSneaking();
        if (state.GetBlock() is DisplayLinkBlock && !isSneaking)
            prompts.SetUse(ChangePrompt);
        else if (prompts.GetHeldItem().GetItem() is DisplayLinkItem)
            prompts.SetUse(FindLinkPrompt(prompts.GetHeldItem(), isSneaking));
        else if (state.GetBlock() is RedstoneLinkBlock)
            ShowLinkPrompt(prompts, state);
        else if (state.GetBlock() is DetectorBlock detector && !isSneaking)
            ShowDetectorPrompt(prompts, detector, state);
        else if (state.GetBlock() is ElevatorContactBlock)
            prompts.SetUse(ChangePrompt);
    }

    private static string FindLinkPrompt(ItemInstance held, bool isSneaking)
    {
        if (DisplayLinkItem.GetTarget(held) == null)
            return TargetPrompt;
        return isSneaking ? ClearPrompt : AttachPrompt;
    }

    private static void ShowDetectorPrompt(ButtonPrompts prompts, DetectorBlock detector, BlockState state)
    {
        (float x, float y, float z) = FindHit(out Direction side);
        if (detector.FindSlot(state, side) is { } slot && slot.Contains(x, y, z))
            prompts.SetUse(FilterPrompt);
        else if (detector is ThresholdSwitchBlock)
            prompts.SetUse(ChangePrompt);
    }

    private static void ShowLinkPrompt(ButtonPrompts prompts, BlockState state)
    {
        if (prompts.GetPlayer().IsSneaking())
        {
            if (prompts.GetHeldItem().IsEmpty())
                prompts.SetUse(ModePrompt);
            return;
        }

        (float x, float y, float z) = FindHit(out _);
        if (LinkSlots.FindHit(state, x, y, z) != null)
            prompts.SetUse(FrequencyPrompt);
    }

    internal static (float X, float Y, float Z) FindHit(out Direction side)
    {
        HitResult hit = Minecraft.GetInstance().HitResult;
        BlockPos pos = hit.AsBlockPos;
        side = hit.Direction;
        return ((float)(hit.Location.X - pos.X), (float)(hit.Location.Y - pos.Y),
            (float)(hit.Location.Z - pos.Z));
    }
}
