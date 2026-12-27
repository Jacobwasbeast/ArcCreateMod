using System;
using System.Collections.Generic;
using ArcCreate.Rails;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Core;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Items;

namespace ArcCreate.Contraptions.Mounted;

public sealed class AssemblerRail : IStringRepresentable
{
    private readonly string _name;
    private readonly Func<Block> _findBlock;
    private readonly Func<bool, Minecart, CartAction> _findAction;

    private AssemblerRail(string name, Func<Block> findBlock, Func<bool, Minecart, CartAction> findAction)
    {
        _name = name;
        _findBlock = findBlock;
        _findAction = findAction;
    }

    internal static AssemblerRail Regular { get; } = new("regular", () => Blocks.Rail,
        (isPowered, cart) => isPowered ? CartAction.Assemble : CartAction.Disassemble);

    internal static AssemblerRail Powered { get; } = new("powered_rail", () => Blocks.PoweredRail,
        (isPowered, cart) => isPowered
            ? CartAction.Assemble | CartAction.Accelerate
            : CartAction.Disassemble | CartAction.Brake);

    internal static AssemblerRail Detector { get; } = new("detector_rail", () => Blocks.DetectorRail,
        (isPowered, cart) => cart.IsVehicle()
            ? CartAction.Disassemble
            : CartAction.Assemble | CartAction.Accelerate);

    internal static AssemblerRail Activator { get; } = new("activator_rail", () => Blocks.ActivatorRail,
        (isPowered, cart) => isPowered ? CartAction.Disassemble : CartAction.None);

    internal static AssemblerRail Controller { get; } = new("controller_rail", () => CreateRails.Controller,
        (isPowered, cart) => isPowered
            ? CartAction.Assemble | CartAction.Push
            : CartAction.Disassemble | CartAction.Brake);

    internal static HashSet<AssemblerRail> All { get; } = new()
    {
        Regular, Powered, Detector, Activator, Controller
    };

    internal Item Item => Item.ByBlock(_findBlock());

    internal static AssemblerRail Find(Block block)
    {
        foreach (AssemblerRail rail in All)
            if (rail._findBlock() == block)
                return rail;
        return null;
    }

    internal static AssemblerRail Find(Item item)
    {
        foreach (AssemblerRail rail in All)
            if (rail.Item == item)
                return rail;
        return null;
    }

    internal CartAction GetAction(bool isPowered, Minecart cart) => _findAction(isPowered, cart);

    internal BlockState GetState(RailShape shape, bool isBackwards)
    {
        var rail = (BaseRailBlock)_findBlock();
        BlockState state = rail.DefaultBlockState.SetValue(rail.GetShapeProperty(), shape);
        return rail is ControllerRailBlock ? state.SetValue(ControllerRailBlock.Backwards, isBackwards) : state;
    }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
