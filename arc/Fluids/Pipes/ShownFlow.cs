namespace ArcCreate.Fluids.Pipes;

internal readonly struct ShownFlow
{
    private readonly PipeStream _stream;
    private readonly bool _isInbound;
    private readonly float _pace;

    internal ShownFlow(PipeStream stream)
    {
        _stream = stream;
        _isInbound = stream is { IsInbound: true };
        _pace = stream?.Pace ?? 0.0f;
    }

    internal bool Matches(PipeStream stream)
    {
        return stream == _stream &&
               (stream == null || stream.IsInbound == _isInbound && (stream.IsComplete || stream.Pace == _pace));
    }
}
