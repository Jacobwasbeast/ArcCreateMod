using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal class SpinningPart : RecordedPart
{
    private const int Sides = 6;
    private readonly Direction _forward;
    private readonly float _shiftU;

    internal SpinningPart(string model, Direction forward, float shiftU = 0.0f) : base(model, Sides)
    {
        _forward = forward;
        _shiftU = shiftU;
    }

    internal void Draw(float x, float y, float z, Direction towards, DirectionAxis axis, float degrees)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        GlStateManager.Rotatef(degrees, axis == DirectionAxis.X ? 1.0f : 0.0f, axis == DirectionAxis.Y ? 1.0f : 0.0f,
            axis == DirectionAxis.Z ? 1.0f : 0.0f);
        DrawHere(towards);
        GlStateManager.PopMatrix();
    }

    internal void DrawHere(Direction towards)
    {
        int list = GetList(towards.Data3D);
        if (list != NoList)
            GlStateManager.CallList(list);
    }

    internal void DrawCentred()
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.5f, 0.5f, 0.5f);
        DrawHere(_forward);
        GlStateManager.PopMatrix();
    }

    protected virtual TextureAtlasSprite GetSprite(JavaModelQuad quad) => quad.Sprite;

    protected override (float U, float V) GetUv(JavaModelQuad quad, int corner)
    {
        float u = 0.0f;
        float v = 0.0f;
        TextureAtlasSprite sprite = GetSprite(quad);
        JavaBlockModels.SpriteUv(quad, sprite, corner, ref u, ref v);
        return (u + _shiftU * (sprite.GetU1(false) - sprite.GetU0(false)), v);
    }

    protected override (float X, float Y, float Z) Turn((float X, float Y, float Z) point, int list)
    {
        Direction towards = Direction.From3DDataValue(list);
        if (towards == _forward)
            return point;
        if (towards == _forward.GetOpposite())
            return _forward.Axis == DirectionAxis.Y ? (point.X, -point.Y, -point.Z) : (-point.X, point.Y, -point.Z);
        float axisX = _forward.StepY * towards.StepZ - _forward.StepZ * towards.StepY;
        float axisY = _forward.StepZ * towards.StepX - _forward.StepX * towards.StepZ;
        float axisZ = _forward.StepX * towards.StepY - _forward.StepY * towards.StepX;
        float along = axisX * point.X + axisY * point.Y + axisZ * point.Z;
        return (axisY * point.Z - axisZ * point.Y + axisX * along, axisZ * point.X - axisX * point.Z + axisY * along,
            axisX * point.Y - axisY * point.X + axisZ * along);
    }
}
