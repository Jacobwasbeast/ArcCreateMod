using System;
using Arc.Api.Client.Rendering;

namespace ArcCreate.Rendering.Trains;

internal static class HeadingArrow
{
    private const int Turns = 16;
    private const int Reach = 7;
    private const float Tip = 6.0f;
    private const float Neck = 0.5f;
    private const float Tail = -5.0f;
    private const float HeadSlope = 0.8f;
    private const float ShaftHalf = 1.2f;
    private const float Border = 1.1f;
    private const float FullTurn = 360.0f;
    private const int Light = unchecked((int)0xFFF8E3A0);
    private const int Dark = unchecked((int)0xFF3E2A20);

    private static readonly ArrowRun[][] s_turns = new ArrowRun[Turns][];

    internal static void Draw(HudDrawContext context, int x, int y, float degrees)
    {
        int turn = (int)Math.Round(degrees * Turns / FullTurn) % Turns;
        turn = turn < 0 ? turn + Turns : turn;
        ArrowRun[] runs = s_turns[turn] ??= Trace(turn);
        foreach (ArrowRun run in runs)
            context.Fill(x + run.X, y + run.Y, x + run.X + run.Length, y + run.Y + 1, run.IsLight ? Light : Dark);
    }

    private static ArrowRun[] Trace(int turn)
    {
        (float sin, float cos) = MathF.SinCos(turn * MathF.Tau / Turns);
        var runs = new System.Collections.Generic.List<ArrowRun>();
        for (int y = -Reach; y <= Reach; y++)
            for (int x = -Reach; x <= Reach; x++)
            {
                float side = Math.Abs(x * cos + y * sin);
                float along = x * sin - y * cos;
                bool isLight = Covers(side, along, 0.0f);
                if (!isLight && !Covers(side, along, Border))
                    continue;
                if (runs.Count > 0 && runs[^1] is var last && last.Y == y && last.X + last.Length == x &&
                    last.IsLight == isLight)
                    runs[^1] = last with { Length = last.Length + 1 };
                else
                    runs.Add(new ArrowRun(x, y, 1, isLight));
            }

        return runs.ToArray();
    }

    private static bool Covers(float side, float along, float border)
    {
        bool isHead = along >= Neck - border && along <= Tip + border && side <= (Tip - along) * HeadSlope + border;
        return isHead || along >= Tail - border && along < Neck && side <= ShaftHalf + border;
    }
}
