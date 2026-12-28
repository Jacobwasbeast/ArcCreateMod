using System;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Gantries;

public sealed class GantryShaftBlockEntity : KineticBlockEntity
{
    private const float SpeedPerBlock = 512.0f;
    private const float FastestMove = 0.49f;

    internal float CarriageSpeed => Math.Clamp(-Speed / SpeedPerBlock, -FastestMove, FastestMove);

    internal bool CanMoveCarriage
    {
        get
        {
            BlockState state = GetState();
            if (!GantryShaftBlock.IsShaft(state) || state.GetValue(GantryShaftBlock.Powered))
                return false;
            GantryPart part = state.GetValue(GantryShaftBlock.Part);
            float speed = CarriageSpeed;
            return speed > 0.0f && (part == GantryPart.Start || part == GantryPart.Middle) ||
                   speed < 0.0f && (part == GantryPart.End || part == GantryPart.Middle);
        }
    }

    public override ulong GetType() => CreateContraptions.GantryShaftType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new GantryShaftBlockEntity();
        Clone(copy);
        return copy;
    }

    internal override float GetLinkRatio(KineticBlockEntity other)
    {
        return other is GantryCarriageBlockEntity carriage ? carriage.GetPinionRatio(this) : 0.0f;
    }

    protected override void OnSpeedChanged(float before)
    {
        base.OnSpeedChanged(before);
        StartCarriages();
    }

    internal void StartCarriages()
    {
        if (!CanMoveCarriage)
            return;
        foreach (Direction side in Direction.Values)
            if (Level.GetBlockEntity(Pos.Relative(side)) is GantryCarriageBlockEntity carriage)
                carriage.StartIfReady();
    }
}
