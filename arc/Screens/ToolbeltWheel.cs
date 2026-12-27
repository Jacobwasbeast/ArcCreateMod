using System;
using ConsolesForever.Client.Gui.Components;

namespace ArcCreate.Screens;

internal readonly struct ToolbeltWheel
{
    internal const int Places = 8;
    internal const int Middle = 8;
    internal const int Deposit = 9;
    internal const int None = -1;

    internal const float DepositDistance = 80.0f;
    internal const float DetachDistance = 40.0f;

    private const float Radius = 40.0f;
    private const float Reach = 100.0f;
    private const float Dead = 5.0f;
    private const float MiddleArea = 150.0f;
    private const float SideReach = 20.0f;
    private const float StartSlide = 10.0f;
    private const float TipGap = 62.0f;
    private const float LargeScale = 1.5f;
    private const float LargeHeight = 240.0f;
    private const float Step = MathF.Tau / Places;
    private const float FirstAngle = -MathF.PI * 0.75f;

    internal ToolbeltWheel(MenuFrame frame)
    {
        Scale = frame.Height > LargeHeight ? LargeScale : 1.0f;
        X = MathF.Floor(frame.Width / 2.0f);
        Y = MathF.Floor(frame.Height / 2.0f);
    }

    internal float X { get; }
    internal float Y { get; }
    internal float Scale { get; }
    internal float TipY => Y + TipGap * Scale;

    internal static int FindPlace(float x, float y)
    {
        float turn = MathF.Atan2(y, x) - FirstAngle + Step / 2.0f + MathF.Tau;
        return (int)(turn / Step) % Places;
    }

    internal (float X, float Y) GetPlace(int place, float fade)
    {
        float distance = (Radius - StartSlide * (1.0f - fade) * (1.0f - fade)) * Scale;
        (float sin, float cos) = MathF.SinCos(FirstAngle + place * Step);
        return (X + cos * distance, Y + sin * distance);
    }

    internal int FindAt(float x, float y, bool hasMiddle)
    {
        x = (x - X) / Scale;
        y = (y - Y) / Scale;
        if (Math.Abs(x - DepositDistance) < SideReach && Math.Abs(y) < SideReach)
            return Deposit;
        float distance = x * x + y * y;
        if (hasMiddle && distance <= MiddleArea)
            return Middle;
        return distance > Dead * Dead && distance < Reach * Reach ? FindPlace(x, y) : None;
    }

    internal bool IsOnDetach(float x, float y)
    {
        x = (x - X) / Scale;
        y = (y - Y) / Scale;
        return Math.Abs(x) < SideReach && y > -Reach + SideReach && y < -SideReach;
    }
}
