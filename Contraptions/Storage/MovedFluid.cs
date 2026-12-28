using Arc.Api.Transfer;
using ArcCreate.Fluids;

namespace ArcCreate.Contraptions.Storage;

internal sealed class MovedFluid : IMovedPart
{
    private readonly FluidCell _cell;
    private readonly string _tag;

    internal MovedFluid(MovedBlock block, string tag, long capacity, bool isEndless)
    {
        Block = block;
        _tag = tag;
        _cell = new FluidCell(capacity, () => IsChanged = true);
        _cell.Load(block.Data.GetCompound(tag));
        Storage = isEndless ? new EndlessFluid(_cell) : _cell;
    }

    public MovedBlock Block { get; }
    public bool IsShown => true;
    public bool IsChanged { get; private set; }
    internal IStorage<FluidVariant> Storage { get; }

    public void Write()
    {
        IsChanged = false;
        Block.Data.Put(_tag, _cell.Save());
        Block.ClientData.Put(_tag, _cell.Save());
    }
}
