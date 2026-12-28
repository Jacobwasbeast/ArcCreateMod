using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Fluids;
using ArcCreate.Fluids.Tanks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Building;

internal sealed class FluidSteps
{
    private const float DropSpread = 0.1f;

    private readonly SceneBuilder _scene;
    private readonly Random _random = new();

    internal FluidSteps(SceneBuilder scene)
    {
        _scene = scene;
    }

    internal static BlockState ClosedPipe()
    {
        BlockState pipe = Named.Block("fluid_pipe");
        foreach (Direction side in Direction.Values)
            pipe = pipe.With(side.GetSerializedName(), "false");
        return pipe;
    }

    internal static BlockState StraightPipe() => ClosedPipe().With("east", "true").With("west", "true");

    internal void Fill(BlockPos pos, LiquidBlock fluid, int amount)
    {
        Change(pos, (storage, transaction) =>
            storage.Insert(FluidVariant.Of(fluid), amount * FluidUnits.Smallest, transaction));
    }

    internal void FillEndless(BlockPos pos, LiquidBlock fluid)
    {
        _scene.World.ModifyBlockEntity<TankBlockEntity>(pos, tank => tank.Controller.Fill(FluidVariant.Of(fluid)));
    }

    internal void Drain(BlockPos pos, int amount)
    {
        Change(pos, (storage, transaction) =>
        {
            var views = new List<IStorageView<FluidVariant>>();
            storage.GetViews(transaction, views);
            if (views.Count > 0 && !views[0].Resource.IsBlank)
                storage.Extract(views[0].Resource, amount * FluidUnits.Smallest, transaction);
        });
    }

    internal ParticleEmitter Drops(LiquidBlock fluid)
    {
        int[] drop = new FluidDrops(FluidVariant.Of(fluid)).Arguments;
        return (particles, at) => particles.Add(CreateMod.FluidDrop.Id, at.X, at.Y, at.Z, Scatter(), Scatter(),
            Scatter(), drop);
    }

    private void Change(BlockPos pos, Action<IStorage<FluidVariant>, Transaction> change)
    {
        _scene.World.ModifyBlockEntity<BlockEntity>(pos, entity =>
        {
            IStorage<FluidVariant> storage = entity is IFluidMachine machine
                ? machine.Cell
                : FluidStorage.Sided.Find(entity.Level, pos, null);
            if (storage == null)
                return;
            using Transaction transaction = Transaction.OpenOuter();
            change(storage, transaction);
            transaction.Commit();
        });
    }

    private float Scatter() => (float)(_random.NextDouble() - 0.5) * 2.0f * DropSpread;
}
