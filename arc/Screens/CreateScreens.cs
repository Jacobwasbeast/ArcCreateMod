using Arc.Api.Client.Hints;
using Arc.Api.Client.Screen;
using Arc.Api.Util;
using ArcCreate.Redstone.Detectors;
using ArcCreate.Sequencing;
using ArcCreate.Settings;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Screens;

internal static class CreateScreens
{
    private const string ChangePrompt = "tooltip.arccreate.change";

    private static ClientScreenType s_number;
    private static ClientScreenType s_sequence;
    private static ClientScreenType s_step;
    private static ClientScreenType s_threshold;

    internal static int NumberId => s_number.SceneId;
    internal static int SequenceId => s_sequence.SceneId;
    internal static int StepId => s_step.SceneId;
    internal static int ThresholdId => s_threshold.SceneId;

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
        BlockNumbers.Opening += OpenNumber;
        SequencedGearshiftBlock.Opening += OpenSequence;
        ThresholdChannel.Opening += OpenThreshold;
        ButtonPromptCallback.Event.Register(ShowPrompt);
    }

    private static void OpenNumber(Player player, BlockPos pos)
    {
        if (player is LocalPlayer local && player.Level.GetBlockEntity(pos) is INumbered numbered)
            s_number.Open(local.UserIndex, new NumberRequest(pos, numbered.Number.Range, numbered.Number.Value,
                numbered is INumberedGroup));
    }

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

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        Player player = prompts.GetPlayer();
        HitResult hit = Minecraft.GetInstance().HitResult;
        if (!player.IsSneaking() && (BlockNumbers.Find(player, player.Level, hit) != null ||
                                     prompts.GetTargetBlock()?.GetBlock() is SequencedGearshiftBlock block &&
                                     block.OpensFor(player, prompts.GetTargetBlock(), hit.Direction)))
            prompts.SetUse(ChangePrompt);
    }
}
