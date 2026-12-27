using Arc.Api.Client.Hints;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Rendering;
using Arc.Api.Event.Player;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Contraptions.Chassis;
using ArcCreate.Contraptions.Glue;
using ArcCreate.Rendering.Outlines;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Rendering.Contraptions;

internal static class GlueOutlines
{
    private const string Prompt = "tooltip.arccreate.glue_";
    private const int Quiet = 0x4D9162;
    private const int Bright = 0x68C586;
    private const int Problem = 0xC5B548;
    private const int Applied = 0xB5F2C6;
    private const float WideLine = 1.0f / 16.0f;
    private const float AppliedLine = 1.0f / 24.0f;
    private const float ThinLine = 1.0f / 64.0f;
    private const float SlimeVolume = 0.5f;
    private const float StartPitch = 0.85f;
    private const float EndPitch = 0.95f;
    private const float FrameVolume = 0.75f;
    private const float SoundRange = 16.0f;

    private static readonly StandaloneTexture s_glue = new("special/glue");
    private static readonly GlueSelection[] s_all = { new(0), new(1), new(2), new(3) };

    internal static void Register()
    {
        UseBlockCallback.Event.Register(Use);
        UseItemCallback.Event.Register(UseInAir);
        AttackBlockCallback.Event.Register((player, level, hand, pos, side) => RemoveAimed(player));
        WorldRenderEvents.AfterEntities.Register(Draw);
        ButtonPromptCallback.Event.Register(ShowPrompt);
        ClientPlayNetworking.RegisterGlobalReceiver(GluePackets.Effect, (client, handler, buffer, sender) =>
        {
            BlockPos pos = buffer.ReadBlockPos();
            GlueEffects.CoverFace(handler.Level, pos, Direction.From3DDataValue(buffer.ReadVarInt()), true);
        });
    }

    private static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        if (player is not LocalPlayer local || hand != InteractionHand.MainHand || !SuperGlueItem.IsHeldBy(player) ||
            !player.MayBuild())
            return InteractionResult.Pass;
        GlueSelection selection = s_all[local.UserIndex];
        if (player.IsSneaking())
            return Discard(selection) ? InteractionResult.Success : InteractionResult.Pass;
        BlockPos pos = hit.AsBlockPos;
        if (ChassisBlock.CanBeSticky(level.GetBlockState(pos), hit.Direction))
            return InteractionResult.Pass;
        if (selection.First == null)
        {
            selection.Start(pos);
            GlueEffects.CoverFace(level, pos, hit.Direction, true);
            Play(level, pos, StartPitch);
            return InteractionResult.Success;
        }

        BlockPos first = selection.First.Value;
        selection.Follow(player, hit);
        if (selection.Confirm(player) is not { } end)
            return InteractionResult.Success;
        Play(level, end, EndPitch);
        Send(local, GluePackets.Area, PacketByteBufs.Create().WriteBlockPos(first).WriteBlockPos(end));
        return InteractionResult.Success;
    }

    private static InteractionResultHolder UseInAir(Player player, Level level, InteractionHand hand)
    {
        bool discards = player is LocalPlayer local && hand == InteractionHand.MainHand && player.IsSneaking() &&
                        SuperGlueItem.IsHeldBy(player) && Discard(s_all[local.UserIndex]);
        return new InteractionResultHolder(discards ? InteractionResult.Success : InteractionResult.Pass,
            player.GetItemInHand(hand));
    }

    private static bool Discard(GlueSelection selection)
    {
        if (selection.First == null)
            return false;
        selection.Discard();
        return true;
    }

    private static InteractionResult RemoveAimed(Player player)
    {
        if (player is not LocalPlayer local || !SuperGlueItem.IsHeldBy(player) || !player.MayBuild() ||
            s_all[local.UserIndex] is not { First: null, Aimed: { } glue } selection)
            return InteractionResult.Pass;
        Send(local, GluePackets.Removal,
            PacketByteBufs.Create().WriteVarInt(glue.Id).WriteBlockPos(selection.AimedAt));
        selection.ForgetAimed();
        return InteractionResult.Fail;
    }

    private static void Draw(WorldRenderContext context)
    {
        if (context.CameraEntity is not LocalPlayer player)
            return;
        GlueSelection selection = s_all[player.UserIndex];
        if (!selection.Follow(player, Minecraft.GetInstance().HitResult))
            return;
        if (selection.IsApplied)
            selection.Group?.Draw(context, Applied, AppliedLine, s_glue);
        if (selection.First != null)
        {
            selection.Area?.Draw(context, selection.CanConfirm && !player.IsSneaking() ? Bright : Problem, WideLine,
                s_glue);
            selection.Group?.Draw(context, Quiet, ThinLine);
            return;
        }

        foreach (SuperGlueEntity glue in selection.Nearby)
            if (glue == selection.Aimed && !selection.IsApplied)
                ClusterOutline.Around(glue.From, glue.To).Draw(context, Bright, WideLine, s_glue);
            else
                BoxOutline.Draw(context, glue.BoundingBox, Quiet, ThinLine);
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        if (prompts.GetPlayer() is not LocalPlayer player || !SuperGlueItem.IsHeldBy(player) || !player.MayBuild())
            return;
        GlueSelection selection = s_all[player.UserIndex];
        BlockState target = prompts.GetTargetBlock();
        if (selection.First != null && player.IsSneaking())
            prompts.SetUse(Prompt + "discard");
        else if (selection.CanConfirm)
            prompts.SetUse(Prompt + "confirm");
        else if (selection.First == null && target != null && !player.IsSneaking())
            prompts.SetUse(Prompt + "select");
        if (selection.First == null && selection.Aimed != null)
            prompts.SetAttack(Prompt + "remove");
        else
            prompts.ClearAttack();
    }

    private static void Play(Level level, BlockPos pos, float pitch)
    {
        level.PlayLocalSound(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, SoundEvents.SlimePlace, SoundSource.Blocks,
            SlimeVolume, pitch, false, SoundRange);
        level.PlayLocalSound(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, SoundEvents.ItemframeAddItem, SoundSource.Blocks,
            FrameVolume, 1.0f, false, SoundRange);
    }

    private static void Send(LocalPlayer player, Identifier channel, PacketByteBuf buffer)
    {
        player.PacketListener.Send(ClientPlayNetworking.CreateC2SPacket(channel, buffer));
    }
}
