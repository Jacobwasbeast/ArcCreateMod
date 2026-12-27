using System;
using System.Globalization;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ArcCreate.Inputs;
using ArcCreate.Schematics;
using ArcCreate.Schematics.Blueprints;
using ArcCreate.Schematics.Files;
using ArcCreate.Schematics.Templates;
using ArcCreate.Screens;
using ArcCreate.Screens.Schematics;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Schematics;

internal sealed class QuillSession
{
    private const string Prefix = "create.schematicAndQuill.";
    private const double AirReach = 10.0;
    private const double SideReach = 70.0;

    private readonly int _pad;
    private Level _level;
    private SchematicExport _export;
    private string _title;
    private BlockPos _aimed;
    private bool _isResized;

    internal QuillSession(int pad)
    {
        _pad = pad;
        Use = new PressedButton(pad, ControllerActionId.Use);
        Attack = new PressedButton(pad, ControllerActionId.Action);
    }

    internal PressedButton Use { get; }
    internal PressedButton Attack { get; }
    internal bool IsHeld { get; private set; }
    internal BlockPos? First { get; private set; }
    internal BlockPos? Second { get; private set; }
    internal Direction Side { get; private set; }
    internal bool IsSelected => Second != null;

    internal BoundingBox Area
    {
        get
        {
            BlockPos to = Second ?? _aimed;
            BlockPos from = First ?? to;
            return BoundingBox.CreateProper(from.X, from.Y, from.Z, to.X, to.Y, to.Z);
        }
    }

    internal void Clear()
    {
        First = null;
        Second = null;
        IsHeld = false;
    }

    internal void Tick(LocalPlayer player)
    {
        if (_level != player.Level)
        {
            Clear();
            _export = null;
        }

        _level = player.Level;
        Use.Tick();
        Attack.Tick();
        if (_export != null && _export.Advance())
            Finish();
        IsHeld = QuillItem.IsHeldBy(player) && !player.IsSpectator();
        if (!IsHeld)
            return;
        _aimed = ViewAim.FindCell(player, AirReach);
        if (Attack.IsDown)
            return;
        Side = IsSelected ? ViewAim.FindSide(player, AreaOutline.GetBox(Area), SideReach) : null;
        if (!_isResized)
            return;
        _isResized = false;
        BoundingBox area = Area;
        PadMessages.Show(_pad, Prefix + "dimensions", Write(area.GetXSpan()), Write(area.GetYSpan()),
            Write(area.GetZSpan()));
    }

    internal void Select()
    {
        if (First == null)
        {
            First = _aimed;
            Tell("firstPos");
        }
        else if (Second == null)
        {
            Second = _aimed;
            Tell("secondPos");
        }
        else
            SchematicScreens.OpenPrompt(_pad);
    }

    internal void Discard()
    {
        if (First == null)
            return;
        First = null;
        Second = null;
        Tell("abort");
    }

    internal void Resize(int step)
    {
        if (Side == null)
            return;
        BoundingBox area = Area;
        int length = Side.Axis == DirectionAxis.X ? area.GetXSpan() :
            Side.Axis == DirectionAxis.Y ? area.GetYSpan() : area.GetZSpan();
        if (length + step < 1)
            return;
        var from = new BlockPos(area.X0, area.Y0, area.Z0);
        var to = new BlockPos(area.X1, area.Y1, area.Z1);
        bool isFar = Side.StepX + Side.StepY + Side.StepZ > 0;
        First = isFar ? from : from.Relative(Side, step);
        Second = isFar ? to.Relative(Side, step) : to;
        _isResized = true;
    }

    internal void Save(LocalPlayer player, string title, bool isConverting)
    {
        if (First is not { } first || Second is not { } second || _export != null)
            return;
        if (SchematicCapture.IsTooLarge(Area))
        {
            PadMessages.Show(_pad, "arccreate.schematic.too_large");
            return;
        }

        _title = title;
        _export = new SchematicExport(player.Level, Area);
        if (isConverting)
            ClientPlayNetworking.Send(player.PacketListener, SchematicPackets.Convert,
                PacketByteBufs.Create().WriteString(title).WriteBlockPos(first).WriteBlockPos(second));
        First = null;
        Second = null;
    }

    private void Finish()
    {
        byte[] file = _export.File;
        _export = null;
        if (file.Length == 0)
        {
            PadMessages.Show(_pad, "arccreate.schematic.save_failed");
            return;
        }

        SchematicFolder folder = SchematicFolder.Local;
        string name = SchematicNames.MakeUnique(_title, folder.List());
        folder.Create();
        folder.Write(name, file);
        PadMessages.Show(_pad, Prefix + "saved", name);
    }

    private void Tell(string key) => PadMessages.Show(_pad, Prefix + key, Array.Empty<string>());

    private static string Write(int number) => number.ToString(CultureInfo.InvariantCulture);
}
