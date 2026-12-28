using System;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Controls;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Contraptions.Elevators;

internal sealed class FloorTask : ControlsTask
{
    private const string Prompt = "tooltip.arccreate.choose_floor";
    private const string FilterTag = "Filter";
    private const float FullTurn = 360.0f;
    private const float StageAngle = 45.0f;
    private const float FastStep = 33.75f;
    private const float SlowStep = 2.25f;
    private const float FirstAngle = 181.0f;
    private const int LastStageDown = 4;
    private const int LastStageUp = 3;

    internal static event Action<Player, ContraptionEntity> Choosing;

    internal static FloorTask Instance { get; } = new();

    internal override void Start(ActorContext context)
    {
        context.Block.Data?.Remove(FilterTag);
        context.Block.ClientData?.Remove(FilterTag);
        (context.FindShown() as ControlsBlockEntity)?.Filter.Set(ItemInstance.Empty);
    }

    internal override string GetPrompt(ActorContext context) => Prompt;

    internal override void Use(ActorContext context, Player player)
    {
        if (!context.Level.IsClientSide)
            return;
        (context.FindShown() as ControlsBlockEntity)?.Press();
        Choosing?.Invoke(player, context.Contraption.Entity);
    }

    internal override void Show(ActorContext context, ControlsBlockEntity shown)
    {
        var cabin = (ElevatorContraption)context.Contraption;
        float angle = shown.Indicator;
        bool isThere = cabin.ShownTarget == cabin.CurrentHeight;
        bool goesDown = isThere ? angle > 0.0f : cabin.ShownTarget <= cabin.CurrentHeight;
        if (angle == 0.0f && !isThere)
        {
            shown.Indicator = goesDown ? FirstAngle : -FirstAngle;
            return;
        }

        int stage = (int)((angle % FullTurn + FullTurn) % FullTurn / StageAngle);
        if (isThere && stage == 0)
        {
            shown.Indicator = 0.0f;
            return;
        }

        float step = stage == (goesDown ? LastStageDown : LastStageUp) ? SlowStep : FastStep;
        shown.Indicator = angle + (goesDown ? step : -step);
    }
}
