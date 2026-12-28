using System.Collections.Generic;
using ArcCreate.ChainConveyors;
using ArcCreate.Decoration.Cloths;
using ArcCreate.Packages;
using ArcCreate.Packages.Orders;
using ArcCreate.Packages.Packagers;
using ArcCreate.Packages.Ports;
using ArcCreate.Ponder.Elements;
using ArcCreate.Stock;
using ArcCreate.Stock.Requesters;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Ponder.Building;

internal sealed class PackageSteps
{
    private const double HopReach = 0.675;
    private const double HopHeight = 0.875;
    private const double HopSpeed = 0.125;

    private static readonly ConsolesForever.Util.Math.Random s_random = new();

    private readonly SceneBuilder _scene;

    internal PackageSteps(SceneBuilder scene)
    {
        _scene = scene;
    }

    internal static ItemInstance MakeBox(params ItemInstance[] contents) => PackageContents.Pack(contents, s_random);

    internal static ItemInstance MakeAddressed(string address)
    {
        var box = new ItemInstance(PackageStyles.Default);
        PackageAddress.Write(box, address);
        return box;
    }

    internal void Pack(BlockPos pos, ItemInstance box)
    {
        _scene.World.ModifyShown<PackagerBlockEntity>(pos, packager => packager.Show(box, false));
    }

    internal void Unpack(BlockPos pos, ItemInstance box)
    {
        _scene.World.ModifyShown<PackagerBlockEntity>(pos, packager => packager.Show(box, true));
    }

    internal void Clear(BlockPos pos)
    {
        _scene.World.ModifyShown<PackagerBlockEntity>(pos, packager => packager.HideBox());
    }

    internal SceneActor HopOffBelt(BlockPos pos, Direction side, ItemInstance box)
    {
        _scene.World.RemoveItemsFromBelt(pos);
        return _scene.World.CreateEntity(world => new PackageEntity(world.Backstage,
            pos.X + 0.5 + side.StepX * HopReach, pos.Y + HopHeight, pos.Z + 0.5 + side.StepZ * HopReach, box)
        {
            Xd = side.StepX * HopSpeed,
            Yd = HopSpeed,
            Zd = side.StepZ * HopSpeed
        });
    }

    internal void Signal(BlockPos pos)
    {
        _scene.Run(stage => stage.World.TriggerEvent(pos, StockSignal.SentEvent, 0));
    }

    internal void Throw(BlockPos frogport, ItemInstance box)
    {
        _scene.World.ModifyBlockEntity<FrogportBlockEntity>(frogport, frog => frog.Tongue.Start(box.Copy(), true));
    }

    internal void ShowChain(BlockPos first, BlockPos second, bool isLinked)
    {
        ShowLink(first, second, isLinked);
        ShowLink(second, first, isLinked);
    }

    internal void SendAlong(BlockPos conveyor, BlockPos to)
    {
        _scene.World.ModifyBlockEntity<ChainConveyorBlockEntity>(conveyor,
            entity => entity.Boxes.SendAlong(to - conveyor));
    }

    internal void RaiseFlag(BlockPos postbox, bool isRaised)
    {
        _scene.World.ModifyBlockEntity<PostboxBlockEntity>(postbox, entity => entity.Contents.SetItem(0,
            isRaised ? new ItemInstance(PackageStyles.Default) : ItemInstance.Empty));
    }

    internal void Lay(BlockPos cloth, ItemInstance item)
    {
        _scene.World.ModifyBlockEntity<TableClothBlockEntity>(cloth, entity => entity.Items.Add(item));
    }

    internal void OpenShop(BlockPos cloth, ItemInstance goods, ItemInstance price)
    {
        PackageOrder order = PackageOrder.OfItems(new List<CountedItem> { new(goods, 1) });
        _scene.World.ModifyBlockEntity<TableClothBlockEntity>(cloth, entity =>
        {
            entity.OpenShop(ProgrammedOrder.Empty with { Order = order }, "", Direction.North);
            entity.Shop.Price.Set(price);
        });
    }

    private void ShowLink(BlockPos conveyor, BlockPos other, bool isLinked)
    {
        _scene.World.ModifyBlockEntity<ChainConveyorBlockEntity>(conveyor,
            entity => entity.ShowLink(other - conveyor, isLinked));
    }
}
