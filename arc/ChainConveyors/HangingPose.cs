using System;
using System.Collections.Generic;
using ArcCreate.Wrenches;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcCreate.ChainConveyors;

internal static class HangingPose
{
    private const float DegreesToRadians = MathF.PI / 180.0f;
    private const float Lean = 15.0f * DegreesToRadians;
    private const float BodySwing = 10.0f * DegreesToRadians;
    private const float LimbSwing = 15.0f * DegreesToRadians;
    private const float SwingSpeed = 0.3f / MathF.PI;
    private const float SwingLead = 10.0f;
    private const float ArmRaise = -150.0f * DegreesToRadians;
    private const float ArmTilt = 15.0f * DegreesToRadians;
    private const float ArmLift = 3.0f;
    private const float FreeArmTilt = 20.0f * DegreesToRadians;
    private const float LegTilt = 10.0f * DegreesToRadians;
    private const float LeadingLegBend = -25.0f * DegreesToRadians;
    private const float LeadingLegLift = 0.2f;
    private const float TrailingLegLift = 0.8f;
    private const float PivotX = 4.5f;
    private const float PivotY = 2.0f;
    private const float LegSpread = 1.9f;

    private static readonly HashSet<HumanoidModel> s_posed = new();

    internal static void Update(HumanoidModel model, Player player, float time)
    {
        bool isHanging = ChainRiders.IsHanging(player);
        if (s_posed.Count != 0 && s_posed.Remove(model))
            Reset(model);
        if (!isHanging)
            return;
        s_posed.Add(model);
        Hang(model, player.GetMainArm() == HumanoidArm.Left == player.GetMainHandItem().GetItem() is WrenchItem, time);
    }

    private static void Hang(HumanoidModel model, bool byLeft, float time)
    {
        int side = byLeft ? -1 : 1;
        float swing = side * (Lean + MathF.Sin((time + SwingLead) * SwingSpeed) * BodySwing);
        float limbs = 0.5f * swing + MathF.Sin(time * SwingSpeed) * LimbSwing;
        (float sin, float cos) = MathF.SinCos(swing);
        ModelPart arm = byLeft ? model.LeftArm : model.RightArm;
        ModelPart freeArm = byLeft ? model.RightArm : model.LeftArm;
        ModelPart leadingLeg = byLeft ? model.LeftLeg : model.RightLeg;
        ModelPart trailingLeg = byLeft ? model.RightLeg : model.LeftLeg;
        arm.Y -= ArmLift;
        float pivotX = arm.X * cos - arm.Y * sin + side * PivotX;
        float pivotY = arm.X * sin + arm.Y * cos + PivotY;
        SetAngles(arm, ArmRaise, side * ArmTilt);
        SetAngles(freeArm, 0.0f, -side * FreeArmTilt + limbs);
        SetAngles(leadingLeg, LeadingLegBend, side * LegTilt + limbs);
        SetAngles(trailingLeg, LegTilt, -side * LegTilt + limbs);
        SetAngles(model.Body, 0.0f, swing);
        leadingLeg.Y -= LeadingLegLift;
        trailingLeg.Y -= TrailingLegLift;
        SwingAround(freeArm, sin, cos);
        SwingAround(leadingLeg, sin, cos);
        SwingAround(trailingLeg, sin, cos);
        model.Head.ZRot = swing;
        model.Hat.ZRot = swing;
        Shift(model.Head, pivotX, pivotY);
        Shift(model.Hat, pivotX, pivotY);
        Shift(model.Body, pivotX, pivotY);
        Shift(freeArm, pivotX, pivotY);
        Shift(leadingLeg, pivotX, pivotY);
        Shift(trailingLeg, pivotX, pivotY);
    }

    private static void SetAngles(ModelPart part, float x, float z)
    {
        part.XRot = x;
        part.YRot = 0.0f;
        part.ZRot = z;
    }

    private static void SwingAround(ModelPart part, float sin, float cos)
    {
        (part.X, part.Y) = (part.X * cos - part.Y * sin, part.X * sin + part.Y * cos);
    }

    private static void Shift(ModelPart part, float x, float y)
    {
        part.X -= x;
        part.Y -= y;
    }

    private static void Reset(HumanoidModel model)
    {
        model.Head.X = 0.0f;
        model.Hat.X = 0.0f;
        model.Body.X = 0.0f;
        model.RightLeg.X = -LegSpread;
        model.LeftLeg.X = LegSpread;
        model.Head.ZRot = 0.0f;
        model.Hat.ZRot = 0.0f;
        model.Body.ZRot = 0.0f;
    }
}
