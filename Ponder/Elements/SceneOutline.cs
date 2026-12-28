using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Building;

namespace ArcCreate.Ponder.Elements;

internal sealed class SceneOutline
{
    internal const float ThinLine = 1.0f / 16.0f;
    internal const float ThickLine = 1.0f / 8.0f;
    private const int FadeTicks = 8;
    private const double ChaseSpeed = 0.5;

    private Eased _from;
    private Eased _to;
    private Vector3d _fromGoal;
    private Vector3d _toGoal;
    private int _left;

    internal SceneOutline(object slot)
    {
        Slot = slot;
    }

    internal object Slot { get; }
    internal Palette Colour { get; private set; }
    internal float Width { get; private set; } = ThinLine;
    internal bool IsLine { get; private set; }
    internal Selection Cluster { get; private set; }
    internal bool IsGone => _left <= 0;

    internal void ShowBox(Vector3d from, Vector3d to, Palette colour)
    {
        if (_left == 0)
        {
            _from.Jump(from);
            _to.Jump(to);
        }

        _fromGoal = from;
        _toGoal = to;
        Keep(colour, ThinLine);
    }

    internal void ShowLine(Vector3d from, Vector3d to, Palette colour, float width)
    {
        IsLine = true;
        _fromGoal = from;
        _toGoal = to;
        _from.Jump(from);
        _to.Jump(to);
        Keep(colour, width);
    }

    internal void ShowCluster(Selection cluster, Palette colour)
    {
        Cluster = cluster;
        Keep(colour, ThinLine);
    }

    internal void Tick()
    {
        _left--;
        _from.Remember();
        _to.Remember();
        _from.Move(_from.Value + (_fromGoal - _from.Value) * ChaseSpeed);
        _to.Move(_to.Value + (_toGoal - _to.Value) * ChaseSpeed);
    }

    internal Vector3d GetFrom(float partialTicks) => _from.Get(partialTicks);

    internal Vector3d GetTo(float partialTicks) => _to.Get(partialTicks);

    internal float GetAlpha(float partialTicks)
    {
        if (_left >= FadeTicks)
            return 1.0f;
        float share = (_left + 1 - partialTicks) / (FadeTicks + 1);
        return share * share * share;
    }

    private void Keep(Palette colour, float width)
    {
        Colour = colour;
        Width = width;
        _left = FadeTicks + 1;
    }
}
