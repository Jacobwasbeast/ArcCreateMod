using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Ponder.Elements;

internal abstract class ModelElement : SceneElement
{
    private Eased _place;
    private Eased _turn;

    protected ModelElement(Vector3d place)
    {
        _place.Jump(place);
        IsVisible = false;
    }

    internal Eased Place => _place;
    internal Eased Turn => _turn;

    internal void MoveTo(Vector3d place, bool isAtOnce)
    {
        if (isAtOnce)
            _place.Jump(place);
        else
            _place.Move(place);
    }

    internal void TurnTo(Vector3d turn, bool isAtOnce)
    {
        if (isAtOnce)
            _turn.Jump(turn);
        else
            _turn.Move(turn);
    }

    internal override void Tick(Playback.SceneStage stage)
    {
        base.Tick(stage);
        _place.Remember();
        _turn.Remember();
    }

    internal abstract void Draw(float partialTicks);
}
