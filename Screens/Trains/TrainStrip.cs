using System;
using ArcCreate.Screens.Boards;
using ArcCreate.Trains.Running;
using ConsolesForever.Client.Gui.Components;

namespace ArcCreate.Screens.Trains;

internal sealed class TrainStrip
{
    internal const float Height = 21.0f;
    private const string IconSheet = "assemble";
    private const int IconU = 2;
    private const int IconV = 205;
    private const int IconRow = 11;
    private const int IconHeight = 10;
    private const int IconRise = 6;
    private const int LeavingTicks = 80;
    private const int LongestShown = 130;
    private const float DistanceShown = 30.0f;
    private const float EdgeFade = 30.0f;
    private const uint Rim = 0xFF373737;
    private const uint Glint = 0xFFFFFFFF;
    private const uint Dark = 0xFF2F1D10;
    private const uint Darker = 0xFF46290F;

    private float _position;
    private int _leaving;

    internal Train Shown { get; private set; }
    internal bool IsLeaving => _leaving > 0;

    internal void Tick(Train imminent, bool isPresent, float width)
    {
        if (Shown == null)
        {
            Shown = imminent;
            if (imminent == null)
                return;
        }

        int length = Measure(Shown);
        float middle = (width - length) / 2.0f - Math.Max(0, length - LongestShown);
        if (_leaving > 0)
        {
            _leaving = Math.Max(0, _leaving - GameTicks.Elapsed);
            float share = Math.Min(1.0f, 1.0f - (_leaving - GameTicks.Partial) / LeavingTicks);
            _position = middle + share * share * share * (width - middle);
            if (_leaving == 0)
                Shown = null;
            return;
        }

        if (imminent != Shown)
        {
            _leaving = LeavingTicks;
            return;
        }

        float left = isPresent ? 0.0f : (float)Shown.Navigation.Distance / DistanceShown;
        _position = middle - (middle + length) * left;
    }

    internal void Draw(MenuPainter painter, float x, float y, float width)
    {
        painter.Rect(x, y, x + width, y + Height, Glint);
        painter.Rect(x, y, x + width - 1.0f, y + Height - 1.0f, Rim);
        painter.Rect(x + 1.0f, y + 1.0f, x + width - 1.0f, y + Height - 1.0f, Darker);
        painter.Rect(x + 2.0f, y + 2.0f, x + width - 2.0f, y + Height - 2.0f, Dark);
        if (Shown == null)
            return;
        float at = _position;
        for (int i = Shown.Carriages.Count - 1; i >= 0; i--)
        {
            (int offset, int length) = GetPart(Shown, i);
            float fade = Math.Min(1.0f, Math.Min(at / EdgeFade, (width - at - length) / EdgeFade));
            if (fade > 0.0f)
                GuiSheets.Draw(painter, IconSheet, IconU + offset, IconV + Shown.Look * IconRow, length, IconHeight,
                    x + MathF.Round(at), y + IconRise, (uint)(fade * 255.0f) << 24 | 0xFFFFFF);
            at += length + 1;
        }
    }

    private static int Measure(Train train)
    {
        int length = -1;
        for (int i = 0; i < train.Carriages.Count; i++)
            length += GetPart(train, i).Length + 1;
        return length;
    }

    private static (int Offset, int Length) GetPart(Train train, int carriage)
    {
        if (carriage == 0)
            return (62, 19);
        if (carriage == train.Carriages.Count - 1 && train.IsDoubleEnded)
            return (0, 19);
        return train.Carriages[carriage].Spacing switch
        {
            < 3 => (34, 7),
            < 9 => (20, 13),
            _ => (42, 19)
        };
    }
}
