using System;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ArcCreate.Inputs;
using ArcCreate.Schematics;
using ArcCreate.Schematics.Blueprints;
using ArcCreate.Schematics.Templates;
using ArcCreate.Screens;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Schematics;

internal sealed class BlueprintSession
{
    private const int SendDelay = 10;
    private const double LeastReach = 4.0;
    private const double MostReach = 100.0;
    private const float QuarterAngle = -90.0f;

    private readonly int _pad;
    private readonly GhostMotion _motion = new();
    private Blueprint? _known;
    private Level _level;
    private SchematicPlacement _aimed;
    private int _slot;
    private int _sendIn;
    private bool _isShown;
    private bool _hasFailed;

    internal BlueprintSession(int pad)
    {
        _pad = pad;
        Use = new PressedButton(pad, ControllerActionId.Use);
        Attack = new PressedButton(pad, ControllerActionId.Action);
    }

    internal PressedButton Use { get; }
    internal PressedButton Attack { get; }
    internal bool IsHeld { get; private set; }
    internal bool IsDeployed { get; private set; }
    internal BlockPos Size { get; private set; }
    internal SchematicPlacement Placement { get; private set; }
    internal SchematicTool Tool { get; set; } = SchematicTools.Deploy;
    internal SchematicGhost Ghost { get; private set; }

    internal SchematicPlacement Shown => Tool == SchematicTools.Deploy && IsHeld ? _aimed : Placement;
    internal bool IsShown => _known != null && _isShown && (IsHeld || IsDeployed);

    internal bool CanUse(SchematicTool tool, LocalPlayer player)
    {
        return (IsDeployed || !tool.NeedsPlacement) && (!tool.NeedsCreative || player.Abilities.Instabuild);
    }

    internal void Clear()
    {
        _known = null;
        _isShown = false;
        _sendIn = 0;
        IsHeld = false;
        Ghost?.Dispose();
        Ghost = null;
    }

    internal void Tick(LocalPlayer player)
    {
        if (_level != player.Level)
            Clear();
        _level = player.Level;
        Use.Tick();
        Attack.Tick();
        FindHeld(player);
        if (_sendIn > 0 && (--_sendIn == 0 || !IsHeld))
            Send(player);
        if (_known == null)
            return;
        if (IsHeld)
        {
            Aim(player);
            Load(player);
        }

        Animate();
    }

    internal void Place(SchematicPlacement placement)
    {
        Placement = placement;
        IsDeployed = true;
        _sendIn = SendDelay;
    }

    internal void Print(LocalPlayer player)
    {
        Send(player);
        ClientPlayNetworking.Send(player.PacketListener, SchematicPackets.Print, PacketByteBufs.Create());
        IsDeployed = false;
        Tool = SchematicTools.Deploy;
        Send(player);
    }

    internal Vec3 GetCentre(float partialTicks) => _motion.GetCentre(partialTicks);

    internal float GetAngle(float partialTicks) => _motion.GetAngle(partialTicks);

    private void FindHeld(LocalPlayer player)
    {
        ItemInstance stack = player.GetMainHandItem();
        Blueprint? held = Blueprint.Read(stack);
        IsHeld = held != null && !player.IsSpectator();
        if (IsHeld)
        {
            if (held == _known && _slot == player.Inventory.Selected)
                return;
            if (held.Value.Key != _known?.Key || _sendIn == 0)
                Adopt(held.Value);
            _slot = player.Inventory.Selected;
            return;
        }

        if (_known is { } known && _sendIn == 0 &&
            Blueprint.Read(player.Inventory.GetItem((uint)_slot))?.Key != known.Key)
            Clear();
    }

    private void Adopt(Blueprint held)
    {
        bool isSame = held.Key == _known?.Key;
        if (!isSame)
            Clear();
        _known = held;
        _hasFailed &= isSame;
        Size = held.Size;
        Placement = held.Placement;
        IsDeployed = held.IsDeployed;
        if (!IsDeployed)
            Tool = SchematicTools.Deploy;
        else if (!isSame)
            Tool = SchematicTools.Push;
    }

    private void Send(LocalPlayer player)
    {
        _sendIn = 0;
        ItemInstance stack = player.Inventory.GetItem((uint)_slot);
        if (Blueprint.Read(stack) is not { } blueprint || blueprint.Key != _known?.Key)
            return;
        blueprint = blueprint with { Placement = Placement, IsDeployed = IsDeployed };
        blueprint.Write(stack);
        _known = blueprint;
        ClientPlayNetworking.Send(player.PacketListener, SchematicPackets.Placement,
            SchematicPackets.WritePlacement(_slot, Placement, IsDeployed));
    }

    private void Aim(LocalPlayer player)
    {
        if (Tool != SchematicTools.Deploy)
            return;
        BoundingBox bounds = Placement.GetBounds(Size);
        double reach = Math.Clamp(Math.Max(bounds.GetXSpan(), bounds.GetZSpan()), LeastReach, MostReach);
        BlockPos aim = ViewAim.FindCell(player, reach);
        _aimed = SchematicPlacement.At(
            new BlockPos(aim.X - bounds.GetXSpan() / 2, aim.Y, aim.Z - bounds.GetZSpan() / 2), Size,
            Placement.Rotation, Placement.Mirror);
    }

    private void Load(LocalPlayer player)
    {
        SchematicDownload download = ClientSchematics.Find(player, _known.Value.Key);
        if (download.IsFailed && !_hasFailed)
        {
            _hasFailed = true;
            PadMessages.Show(_pad, "arccreate.schematic.load_failed");
        }

        if (download.Template is not { } template || Ghost?.Template == template && Ghost.Mirror == Placement.Mirror)
            return;
        Ghost?.Dispose();
        Ghost = new SchematicGhost(player.Level, template, Placement.Mirror);
    }

    private void Animate()
    {
        BoundingBox bounds = Shown.GetBounds(Size);
        var centre = new Vec3((bounds.X0 + bounds.X1 + 1) / 2.0, bounds.Y0, (bounds.Z0 + bounds.Z1 + 1) / 2.0);
        float angle = Shown.Quarters * QuarterAngle;
        if (_isShown)
            _motion.Tick(centre, angle);
        else
            _motion.Set(centre, angle);
        _isShown = true;
    }
}
