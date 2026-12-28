using Arc.Api.Transfer;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Pipes;

internal sealed class PipeConnection
{
    private const string InTag = "In";
    private const string OutTag = "Out";
    private const string FluidTag = "Fluid";
    private const string InboundTag = "Inbound";
    private const string ProgressTag = "Progress";
    private const string SpillTag = "Spill";

    private PipeEnd _lastEnd;
    private PipeNetwork _network;

    internal PipeConnection(PipeFlow pipe, Direction side)
    {
        Pipe = pipe;
        Side = side;
    }

    internal PipeFlow Pipe { get; }
    internal Direction Side { get; }
    internal PipeEnd End { get; private set; }
    internal PipeStream Stream { get; private set; }
    internal float In { get; private set; }
    internal float Out { get; private set; }
    internal bool HasPressure => In != 0.0f || Out != 0.0f;
    internal bool IsActive => HasPressure || Stream != null;
    internal bool IsSpilling => Stream != null && End is OpenEnd;

    internal FluidVariant Arriving
    {
        get => Stream is { IsInbound: true, IsComplete: true } ? Stream.Fluid : FluidVariant.Blank;
    }

    internal void AddPressure(bool inbound, float pressure)
    {
        if (inbound)
            In += pressure;
        else
            Out += pressure;
    }

    internal void SetPressure(float inbound, float outbound)
    {
        In = inbound;
        Out = outbound;
    }

    internal void Reset()
    {
        SetPressure(0.0f, 0.0f);
        _lastEnd = End ?? _lastEnd;
        End = null;
        ResetNetwork();
    }

    internal void ResetNetwork() => _network?.Reset();

    internal bool FindEnd()
    {
        if (End == null)
            End = PipeSearch.FindEnd(Pipe, Side, _lastEnd as OpenEnd);
        return End != null;
    }

    internal bool TurnStream()
    {
        if (Stream == null || In == Out || In != 0.0f && Out != 0.0f || Stream.IsInbound == In > Out)
            return false;
        Stream.IsInbound = !Stream.IsInbound;
        if (!Stream.IsComplete)
            Stream = null;
        return true;
    }

    internal bool Flow(FluidVariant inside)
    {
        PipeNetwork network = _network;
        _network = null;
        if (End == null)
            return false;
        bool isPushedIn = In > Out;
        if (Stream == null)
            return HasPressure && (Start(isPushedIn, inside) || Start(!isPushedIn, inside));
        FluidVariant given = Stream.IsInbound ? Offer() : inside;
        if (!HasPressure || !given.Equals(Stream.Fluid))
        {
            Stream = null;
            return true;
        }

        if (Stream.IsInbound != isPushedIn && (isPushedIn || !inside.IsBlank))
        {
            PipePropagator.ResetNetworks(Pipe, Side);
            Start(isPushedIn, inside);
            return true;
        }

        if (!End.IsReservoir || !Stream.IsInbound)
            return false;
        _network = network ?? new PipeNetwork(this);
        _network.Tick(End.Storage);
        return false;
    }

    internal void Advance() => Stream?.Advance(Stream.IsInbound ? In : Out);

    private bool Start(bool inbound, FluidVariant inside)
    {
        if ((inbound ? In : Out) == 0.0f)
            return false;
        FluidVariant fluid = inbound ? Offer() : inside;
        if (fluid.IsBlank)
            return false;
        Stream = new PipeStream(fluid, inbound);
        return true;
    }

    private FluidVariant Offer()
    {
        FluidVariant fluid = End.Offer(Pipe);
        return fluid.IsBlank || Pipe.LetsIn(fluid) ? fluid : FluidVariant.Blank;
    }

    internal void Load(CompoundTag tag)
    {
        SetPressure(tag.GetFloat(InTag), tag.GetFloat(OutTag));
        FluidVariant fluid = FluidTags.Load(tag.GetCompound(FluidTag));
        Stream = fluid.IsBlank
            ? null
            : new PipeStream(fluid, tag.GetBoolean(InboundTag), tag.GetFloat(ProgressTag));
        if (!tag.Contains(SpillTag))
            return;
        var spill = new OpenEnd(Pipe, Side);
        spill.Load(tag.GetCompound(SpillTag));
        _lastEnd = spill;
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutFloat(InTag, In);
        tag.PutFloat(OutTag, Out);
        if (Stream != null)
        {
            tag.Put(FluidTag, FluidTags.Save(Stream.Fluid));
            tag.PutBoolean(InboundTag, Stream.IsInbound);
            tag.PutFloat(ProgressTag, Stream.Progress);
        }

        if ((End ?? _lastEnd) is OpenEnd spill)
            tag.Put(SpillTag, spill.Save());
        return tag;
    }
}
