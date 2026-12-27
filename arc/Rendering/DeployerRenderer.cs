using ArcCreate.Deployers;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal sealed class DeployerRenderer : KineticRenderer
{
    private const float QuarterTurn = 90.0f;
    private const float HalfTurn = 180.0f;
    private const float HandDepth = -11.0f / 16.0f;
    private const float PunchLift = 1.0f / 8.0f;
    private const float PunchDepth = -1.0f / 16.0f;
    private const float PunchScale = 0.75f;
    private const float SolidScale = 0.75f - 1.0f / 64.0f;
    private const float FlatScale = 0.5f;
    private const float ShownSolidLift = 9.0f / 16.0f;
    private const float ShownFlatLift = 11.0f / 16.0f;
    private const float ShownSolidScale = 1.25f;
    private const double FullTurn = 360.0;

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        var deployer = (DeployerBlockEntity)entity;
        Direction facing = FacingKineticBlock.FacingOf(state);
        DirectionAxis axis = block.GetRotationAxis(state);
        SpinningParts.Shaft.Draw(x, y, z, AxisMath.Positive(axis), axis,
            Turned(deployer.Speed, partialTicks) + GetOffset(axis, deployer.Pos));
        float offset = deployer.GetHandOffset(partialTicks);
        float handX = x + facing.StepX * offset;
        float handY = y + facing.StepY * offset;
        float handZ = z + facing.StepZ * offset;
        ItemInstance held = deployer.Inventory.Held;
        SpinningPart hand = deployer.IsPunching ? MachineParts.PunchingHand :
            held.IsEmpty() ? MachineParts.PointingHand : MachineParts.HoldingHand;
        DrawArm(state, hand, handX, handY, handZ);
        if (!held.IsEmpty())
            DrawItem(deployer, held, facing, handX, handY, handZ, partialTicks);
        if (!deployer.Filter.Item.IsEmpty() && FilterPainter.IsSeen(x, y, z))
            DrawFilters(deployer.Filter.Item, facing, axis, x, y, z);
    }

    internal static void DrawArm(BlockState state, SpinningPart hand, float x, float y, float z)
    {
        Direction facing = FacingKineticBlock.FacingOf(state);
        bool isTurned = DeployerBlock.IsAlongFirst(state) != (facing.Axis == DirectionAxis.Z);
        MachineParts.DeployerPole.Draw(x, y, z, facing, facing.Axis, isTurned ? QuarterTurn : 0.0f);
        hand.Draw(x, y, z, facing, facing.Axis, 0.0f);
    }

    private static void DrawItem(DeployerBlockEntity deployer, ItemInstance held, Direction facing, float x, float y,
        float z, float partialTicks)
    {
        bool isSolid = BeltItemPainter.IsSolid(held);
        bool isShown = facing == Direction.UP && deployer.Speed == 0.0f && !deployer.IsPunching;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        TransformType transform = TransformType.Ground;
        float scale = isSolid ? ShownSolidScale : 1.0f;
        if (isShown)
        {
            GlStateManager.Translatef(0.0f, isSolid ? ShownSolidLift : ShownFlatLift, 0.0f);
            GlStateManager.Rotatef((float)(RotationClock.GetTime(partialTicks) % FullTurn), 0.0f, 1.0f, 0.0f);
        }
        else
        {
            GlStateManager.Rotatef(facing.Axis == DirectionAxis.Y ? HalfTurn : HalfTurn - QuarterTurn * facing.Data2D,
                0.0f, 1.0f, 0.0f);
            GlStateManager.Rotatef(QuarterTurn * facing.StepY, 1.0f, 0.0f, 0.0f);
            GlStateManager.Translatef(0.0f, 0.0f, HandDepth);
            transform = TransformType.Fixed;
            scale = isSolid ? SolidScale : FlatScale;
        }

        if (deployer.IsPunching)
        {
            GlStateManager.Translatef(0.0f, PunchLift, PunchDepth);
            transform = TransformType.ThirdPersonRightHand;
            scale = PunchScale;
        }

        GlStateManager.Scalef(scale, scale, scale);
        Minecraft.GetInstance().ItemRenderer.RenderStatic(held, null, transform, 1.0f, false, null);
        GlStateManager.PopMatrix();
    }

    private static void DrawFilters(ItemInstance item, Direction facing, DirectionAxis axis, float x, float y,
        float z)
    {
        for (int i = 0; i < Direction.Values.Count; i++)
            if (FacingSlots.Find(Direction.Values[i], facing, axis) is { } slot)
                FilterPainter.Draw(item, slot, x, y, z);
    }
}
