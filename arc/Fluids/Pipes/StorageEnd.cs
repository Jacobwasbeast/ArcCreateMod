using System.Collections.Generic;
using Arc.Api.Transfer;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Pipes;

internal sealed class StorageEnd : PipeEnd
{
    private const int LookInterval = 5;

    private readonly Level _level;
    private readonly BlockPos _pos;
    private readonly Direction _side;
    private readonly List<IStorageView<FluidVariant>> _views = new();
    private FluidVariant _offered = FluidVariant.Blank;
    private int _untilLook;

    internal StorageEnd(Level level, BlockPos pos, Direction side)
    {
        _level = level;
        _pos = pos;
        _side = side;
    }

    internal override bool IsReservoir => true;
    internal override IStorage<FluidVariant> Storage => FluidStorage.Sided.Find(_level, _pos, _side);

    internal override FluidVariant Offer(PipeFlow taker)
    {
        if (_untilLook-- > 0)
            return _offered;
        _untilLook = LookInterval - 1;
        _offered = Look(taker);
        return _offered;
    }

    private FluidVariant Look(PipeFlow taker)
    {
        if (Storage is not { } storage)
            return FluidVariant.Blank;
        using Transaction transaction = Transaction.OpenOuter();
        _views.Clear();
        storage.GetViews(transaction, _views);
        foreach (IStorageView<FluidVariant> view in _views)
        {
            FluidVariant fluid = view.Resource;
            if (!fluid.IsBlank && taker.LetsIn(fluid) && view.Extract(fluid, FluidUnits.Smallest, transaction) > 0)
                return fluid;
        }

        return FluidVariant.Blank;
    }
}
