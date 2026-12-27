using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Elements;
using ArcCreate.Ponder.Playback;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Building;

internal sealed class OverlaySteps
{
    private const double Pixel = 1.0 / 16.0;
    private const double ScrollReach = 1.0 / 4.0;
    private const double RepeaterReach = 1.0 / 6.0;
    private const double RepeaterHeight = 3.0 / 16.0;
    private const double SlotReach = 0.1;
    private const double SlotDepth = -3.0 / 128.0;
    private const double SideSlotReach = 11.0 / 128.0;
    private const int FirstOutlineTicks = 1;

    private readonly SceneBuilder _scene;

    internal OverlaySteps(SceneBuilder scene)
    {
        _scene = scene;
    }

    internal TextSettings ShowText(int ticks) => ShowText(ticks, null);

    internal TextSettings ShowOutlineWithText(Selection selection, int ticks)
    {
        return ShowText(ticks, selection).PointAt(selection.Centre);
    }

    internal InputSettings ShowControls(Vector3d target, PointFrom side, int ticks)
    {
        var window = new InputWindow(target, side);
        _scene.Add(new WindowStep(window, ticks));
        return new InputSettings(window);
    }

    internal void ShowOutline(Palette colour, object slot, Selection selection, int ticks)
    {
        _scene.Add(new OutlineStep(ticks, stage => stage.ShowOutline(slot, selection, colour)));
    }

    internal void ChaseBoundingBoxOutline(Palette colour, object slot, SceneBox box, int ticks)
    {
        _scene.Add(new OutlineStep(ticks, stage => stage.Outlines.Get(slot).ShowBox(box.From, box.To, colour)));
    }

    internal void ShowLine(Palette colour, Vector3d from, Vector3d to, int ticks)
    {
        ShowLine(colour, from, to, ticks, SceneOutline.ThinLine);
    }

    internal void ShowBigLine(Palette colour, Vector3d from, Vector3d to, int ticks)
    {
        ShowLine(colour, from, to, ticks, SceneOutline.ThickLine);
    }

    internal void ShowCenteredScrollInput(BlockPos pos, Direction side, int ticks)
    {
        ShowScrollInput(Points.BlockSurface(pos, side), side, ticks);
    }

    internal void ShowScrollInput(Vector3d at, Direction side, int ticks)
    {
        ShowSlot(at, new Vector3d(side.Axis == DirectionAxis.X ? Pixel : ScrollReach,
            side.Axis == DirectionAxis.Y ? Pixel : ScrollReach,
            side.Axis == DirectionAxis.Z ? Pixel : ScrollReach), ticks);
    }

    internal void ShowRepeaterScrollInput(BlockPos pos, int ticks)
    {
        ShowSlot(Points.BlockSurface(pos, Direction.Down) + new Vector3d(0.0, RepeaterHeight, 0.0),
            new Vector3d(RepeaterReach, Pixel, RepeaterReach), ticks);
    }

    internal void ShowFilterSlotInput(Vector3d at, int ticks)
    {
        ShowSlot(at, new Vector3d(SlotReach, SlotReach, SlotReach), ticks);
    }

    internal void ShowFilterSlotInput(Vector3d at, Direction side, int ticks)
    {
        Vector3d step = Vector3d.StepOf(side);
        ShowSlot(at + step * SlotDepth, new Vector3d(side.Axis == DirectionAxis.X ? 0.0 : SideSlotReach,
            side.Axis == DirectionAxis.Y ? 0.0 : SideSlotReach,
            side.Axis == DirectionAxis.Z ? 0.0 : SideSlotReach), ticks);
    }

    private TextSettings ShowText(int ticks, Selection outlined)
    {
        var window = new TextWindow();
        _scene.Add(new WindowStep(window, ticks, outlined));
        return new TextSettings(_scene, window);
    }

    private void ShowLine(Palette colour, Vector3d from, Vector3d to, int ticks, float width)
    {
        _scene.Add(new OutlineStep(ticks, stage => stage.Outlines.Get(from).ShowLine(from, to, colour, width)));
    }

    private void ShowSlot(Vector3d at, Vector3d reach, int ticks)
    {
        var slot = new object();
        ChaseBoundingBoxOutline(Palette.White, slot, new SceneBox(at, at), FirstOutlineTicks);
        ChaseBoundingBoxOutline(Palette.White, slot, new SceneBox(at - reach, at + reach), ticks);
    }
}
