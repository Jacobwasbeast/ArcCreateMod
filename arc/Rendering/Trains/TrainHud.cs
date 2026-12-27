using System;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Inputs;
using ArcCreate.Screens.Boards;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Driving;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;

namespace ArcCreate.Rendering.Trains;

internal static class TrainHud
{
    private const string Sheet = "widgets";
    private const int BarWidth = 182;
    private const int BarHeight = 5;
    private const int SpeedV = 185;
    private const int EmptyV = 190;
    private const int ThrottleV = 195;
    private const int FrameV = 200;
    private const int FrameWidth = 186;
    private const int FrameHeight = 7;
    private const int PointerV = 209;
    private const int PointerWidth = 6;
    private const int PointerHeight = 9;
    private const int DialU = 77;
    private const int DialV = 165;
    private const int DialWidth = 28;
    private const int DialHeight = 20;
    private const int Rise = 7;
    private const int ArrowDrop = -9;
    private const int PromptRise = 18;
    private const int PromptV = 230;
    private const int PromptHeight = 16;
    private const int PromptLeftU = 8;
    private const int PromptRightU = 11;
    private const int PromptCap = 3;
    private const int PromptTextTop = 4;
    private const int PromptPadding = 10;
    private const int TextColor = unchecked((int)0xFF544D45);
    private const int BarTall = 7;
    private const float SteerAngle = 45.0f;
    private const float QuarterTurn = 90.0f;
    private const float StraightAhead = 60.0f;

    internal static void Register()
    {
        HudLayerRegistry.AttachAfter(VanillaHudLayers.Hotbar, new Identifier(CreateMod.Id, "train"), Draw);
    }

    private static void Draw(HudDrawContext context, float tickDelta)
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[context.PlayerId];
        if (player is not { UserIndex: >= 0 } || DriveSession.Of(player) is not { IsDriving: true } session)
            return;
        int left = context.HotbarLeft;
        int top = context.HotbarTop - Rise;
        DrawPart(context, 0, FrameV, FrameWidth, FrameHeight, left - 2, top + 1);
        DrawPart(context, 0, EmptyV, BarWidth, BarHeight, left, top);
        DrawPart(context, 0, SpeedV, (int)(BarWidth * session.GetSpeed(tickDelta)), BarHeight, left, top);
        DrawPrompt(context, session, tickDelta, left + BarWidth / 2,
            Math.Min(context.StatusTop, top - DialHeight) - PromptRise);
        DrawPart(context, DialU, DialV, DialWidth, DialHeight, left + DialU, top - DialHeight);
        int limit = Math.Max(1, (int)(BarWidth * session.GetThrottle(tickDelta)));
        DrawPart(context, limit, ThrottleV, BarWidth - limit, BarHeight, left + limit, top);
        DrawPart(context, 0, PointerV, PointerWidth, PointerHeight, left + limit - PointerWidth / 2, top - 2);
        if (session.Body is { } body)
            HeadingArrow.Draw(context, left + BarWidth / 2, top + ArrowDrop, FindHeading(player, session, body));
    }

    private static float FindHeading(LocalPlayer player, DriveSession session, CarriageEntity body)
    {
        bool isReversing = MoveButtons.IsDown(session.Buttons, MoveButtons.Back);
        bool isInverted = body.Contraption is CarriageContraption contraption &&
                          contraption.Blocks.TryGetValue(session.Controls, out MovedBlock block) &&
                          block.State.GetBlock() is TrainControlsBlock &&
                          TrainControlsBlock.GetFacing(block.State) != contraption.Rear;
        float steer = (MoveButtons.IsDown(session.Buttons, MoveButtons.Left) ? -SteerAngle : 0.0f) +
                      (MoveButtons.IsDown(session.Buttons, MoveButtons.Right) ? SteerAngle : 0.0f);
        float ahead = Angles.Shortest(player.YRot, body.Yaw) +
                      (isInverted ^ isReversing ? -QuarterTurn : QuarterTurn);
        return (Math.Abs(ahead) < StraightAhead ? 0.0f : ahead) + (isReversing ? -steer : steer);
    }

    private static void DrawPrompt(HudDrawContext context, DriveSession session, float tickDelta, int middle, int y)
    {
        int width = (int)session.GetPromptWidth(tickDelta);
        if (width <= 1)
            return;
        int x = middle - width / 2;
        DrawPart(context, PromptLeftU, PointerV, PromptCap, PromptHeight, x - PromptCap, y);
        DrawPart(context, PromptRightU, PointerV, PromptCap, PromptHeight, x + width, y);
        DrawPart(context, (int)(GuiSheets.Size - width) / 2, PromptV, width, PromptHeight, x, y);
        int needed = DrivePrompts.Measure(session.Status);
        if (session.Status.Prompt == DrivePrompt.None || needed >= width - PromptPadding)
            return;
        if (session.Status.Prompt == DrivePrompt.Approaching)
            DrawProgress(context, session.Status.Progress, middle - needed / 2, y + PromptTextTop);
        else
            context.DrawText(DrivePrompts.Describe(session.Status), middle - needed / 2, y + PromptTextTop, TextColor,
                false);
    }

    private static void DrawProgress(HudDrawContext context, float progress, int x, int y)
    {
        int covered = (int)(progress * DrivePrompts.ProgressBars);
        int color = Mix(progress);
        for (int bar = 0; bar < DrivePrompts.ProgressBars; bar++)
        {
            int left = x + bar * DrivePrompts.BarStep;
            context.Fill(left, y, left + 1, y + BarTall, bar < covered ? color : TextColor);
        }
    }

    private static int Mix(float share)
    {
        int red = (int)(0xFF + (0x52 - 0xFF) * share);
        int green = (int)(0xC2 + (0x99 - 0xC2) * share);
        int blue = (int)(0x44 + (0x15 - 0x44) * share);
        return 0xFF << 24 | red << 16 | green << 8 | blue;
    }

    private static void DrawPart(HudDrawContext context, int u, int v, int width, int height, int x, int y)
    {
        if (width > 0)
            GuiSheets.Draw(context.GetPainter(), Sheet, u, v, width, height, x, y);
    }
}
