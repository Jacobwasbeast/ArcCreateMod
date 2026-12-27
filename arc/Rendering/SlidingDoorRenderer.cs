using System.Collections.Generic;
using Arc.Api.Client.Models;
using ArcCreate.Decoration.Doors;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcCreate.Rendering;

internal sealed class SlidingDoorRenderer : BlockEntityRenderer
{
    private const float SlideLength = 13.0f / 16.0f;
    private const float OutLength = 1.0f / 32.0f;
    private const float OutPace = 10.0f;
    private const float Gap = 1.0f / 512.0f;
    private const float FoldTurn = 91.0f;
    private const float UnfoldTurn = 181.0f;
    private const float RightAngle = 90.0f;
    private const string Bottom = "block_bottom";
    private const string Top = "block_top";

    private static readonly Dictionary<Block, SpinningPart[]> s_parts = new();
    private static readonly HashSet<string> s_models = new();

    internal static void Load(ModelLoadingContext context)
    {
        foreach (SlidingDoorBlock door in CreateDoors.Sliding)
        {
            SpinningPart[] parts = MakeParts(door);
            s_parts[door] = parts;
            foreach (SpinningPart part in parts)
                part.Request(context);
            s_models.Add(CreateMod.Id + ":" + GetPath(door, Bottom));
            s_models.Add(CreateMod.Id + ":" + GetPath(door, Top));
        }

        context.ModifyAfterBake((variant, atlas, model) =>
            s_models.Contains(variant.Id.ToString()) ? new HideableModel(model, IsShown) : model);
    }

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var entity = (SlidingDoorBlockEntity)blockEntity;
        BlockState state = entity.State;
        if (breakProgress >= 0 || state.GetBlock() is not SlidingDoorBlock door ||
            !entity.IsMoving(state))
            return;
        BindTexture(Textures.BlocksLocation);
        float slide = entity.GetSlide(a);
        Direction facing = state.GetValue(DoorBlock.Facing);
        float outward = Mth.Clamp(slide * OutPace, 0.0f, 1.0f) * OutLength;
        float eased = slide * slide;
        float atX = (float)x + facing.StepX * outward;
        float atZ = (float)z + facing.StepZ * outward;
        bool isRight = state.GetValue(DoorBlock.Hinge) == DoorBlock.Right;
        if (door.Folds)
            DrawFolding(s_parts[door], atX, (float)y - Gap, atZ, facing, isRight, eased);
        else
            DrawSliding(s_parts[door], atX, (float)y, atZ, facing, isRight, eased * SlideLength);
    }

    private static bool IsShown(BlockState state) => state.GetValue(SlidingDoorBlock.Shown);

    private static SpinningPart[] MakeParts(SlidingDoorBlock door)
    {
        return new[]
        {
            new SpinningPart(GetPath(door, door.Folds ? "fold_left" : Bottom), Direction.East),
            new SpinningPart(GetPath(door, door.Folds ? "fold_right" : Top), Direction.East)
        };
    }

    private static string GetPath(SlidingDoorBlock door, string model)
    {
        return "block/" + Block.BlockRegistry.GetKey(door).Path + "/" + model;
    }

    private static void DrawSliding(SpinningPart[] parts, float x, float y, float z, Direction facing, bool isRight,
        float slide)
    {
        Direction along = isRight ? facing.GetClockWise() : facing.GetCounterClockWise();
        x += along.StepX * slide;
        z += along.StepZ * slide;
        parts[0].Draw(x, y, z, facing, DirectionAxis.Y, 0.0f);
        parts[1].Draw(x, y + 1.0f - Gap, z, facing, DirectionAxis.Y, 0.0f);
    }

    private static void DrawFolding(SpinningPart[] parts, float x, float y, float z, Direction facing, bool isRight,
        float folded)
    {
        float side = isRight ? -1.0f : 1.0f;
        for (int i = 0; i < parts.Length; i++)
        {
            bool isHinged = i == 0;
            GlStateManager.PushMatrix();
            GlStateManager.Translatef(x + 0.5f, y, z + 0.5f);
            GlStateManager.Rotatef(-RightAngle * facing.GetClockWise().Data2D, 0.0f, 1.0f, 0.0f);
            GlStateManager.Translatef(-0.5f, 0.0f, isRight ? 0.5f : -0.5f);
            GlStateManager.Rotatef(FoldTurn * side * folded, 0.0f, 1.0f, 0.0f);
            if (!isHinged)
            {
                GlStateManager.Translatef(0.0f, 0.0f, side * 0.5f);
                GlStateManager.Rotatef(-UnfoldTurn * side * folded, 0.0f, 1.0f, 0.0f);
            }

            parts[isHinged != isRight ? 0 : 1].Draw(0.0f, 0.0f, isRight ? -0.5f : 0.0f, Direction.East,
                DirectionAxis.Y, 0.0f);
            GlStateManager.PopMatrix();
        }
    }
}
