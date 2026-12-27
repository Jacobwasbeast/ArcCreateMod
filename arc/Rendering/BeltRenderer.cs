using System;
using System.Collections.Generic;
using ArcCreate.Belts;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal sealed class BeltRenderer : KineticRenderer
{
    private const int First = 0;
    private const int Between = 1;
    private const int Last = 2;
    private const float Quarter = 90.0f;
    private const double SpeedPerTurn = 31.5 * 16.0;
    private const float FlatScroll = 0.5f;
    private const float DiagonalScroll = 3.0f / 8.0f;
    private const string Folder = "create:textures/block/belt";

    private static readonly string[] s_plain = NameTextures("_");
    private static readonly Dictionary<DyeColor, string[]> s_dyed = new();

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        var belt = (BeltBlockEntity)entity;
        if (!BeltBlock.IsBelt(state) || !belt.IsLinked)
            return;
        if (BeltBlock.HasPulley(state))
        {
            DirectionAxis axis = block.GetRotationAxis(state);
            SpinningParts.BeltPulley.Draw(x, y, z, AxisMath.Positive(axis), axis,
                Turned(belt.Speed, partialTicks) + GetOffset(axis, belt.Pos));
        }

        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        DrawSurface(belt, BeltBlock.PartOf(state), partialTicks);
        GlStateManager.PopMatrix();
        BeltItemPainter.Draw(belt, x, y, z, partialTicks);
    }

    private static void DrawSurface(BeltBlockEntity belt, BeltPart part, float partialTicks)
    {
        BeltPath path = belt.Path;
        BeltSlope slope = path.Slope;
        bool sideways = slope == BeltSlope.Sideways;
        bool vertical = slope == BeltSlope.Vertical;
        float yaw = path.Facing.ToYRot();
        GlStateManager.Rotatef(
            (path.AlongX ? -yaw : yaw) + (slope == BeltSlope.Upward ? 2.0f * Quarter : 0.0f) +
            (sideways ? 3.0f * Quarter : 0.0f), 0.0f, 1.0f, 0.0f);
        if (sideways)
            GlStateManager.Rotatef(Quarter, 0.0f, 0.0f, 1.0f);
        if (sideways || vertical)
            GlStateManager.Rotatef(Quarter, 1.0f, 0.0f, 0.0f);
        int shape = part == BeltPart.Start ? First : part == BeltPart.End ? Last : Between;
        if (slope == BeltSlope.Downward || (vertical && path.IsPositive))
            shape = Last - shape;
        bool reversed = slope.IsDiagonal ? slope == BeltSlope.Downward != path.AlongX
            : sideways ? !path.IsPositive
            : path.AlongX;
        double turns = belt.Speed * GetTime(partialTicks) / SpeedPerTurn;
        if (reversed == path.IsPositive)
            turns = -turns;
        Textures textures = Minecraft.GetInstance().Textures;
        textures.Bind(textures.LoadTexture(TextureName.Unindexed, GetTexture(belt.Color, slope.IsDiagonal)));
        if (slope.IsDiagonal)
        {
            BeltSurfaces.Diagonal(shape).Draw(GetScroll(turns, DiagonalScroll));
            return;
        }

        BeltSurfaces.Top(shape).Draw(GetScroll(turns, FlatScroll));
        BeltSurfaces.Bottom(shape).Draw(GetScroll(turns + 0.5, FlatScroll));
    }

    private static float GetScroll(double turns, float length) => (float)(turns - Math.Floor(turns)) * length;

    private static string GetTexture(DyeColor color, bool diagonal)
    {
        string[] names = s_plain;
        if (color != null && !s_dyed.TryGetValue(color, out names))
            s_dyed[color] = names = NameTextures("/" + color.GetSerializedName() + "_");
        return names[diagonal ? 1 : 0];
    }

    private static string[] NameTextures(string name)
    {
        return new[] { Folder + name + "scroll.png", Folder + name + "diagonal_scroll.png" };
    }
}
