using System;
using System.Globalization;
using Arc.Api.Client.Screen;
using ArcCreate.Rendering.Schematics;
using ArcCreate.Schematics.Blueprints;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Schematics;

internal sealed class PlacementScene : PanelScene
{
    private const int AxisCount = 3;
    private const int RotationRow = 3;
    private const int MirrorRow = 4;
    private const int FirstLabel = 5;
    private const int LongestNumber = 9;
    private const int Furthest = 29_999_999;
    private const string PositionKey = "create.schematic.position";
    private const string AxisNames = "XYZ";

    private static readonly string[] s_rotations = { "none", "cw90", "cw180", "cw270" };
    private static readonly string[] s_mirrors = { "none", "leftRight", "frontBack" };

    private readonly int[] _corner;
    private readonly BlockPos _size;
    private int _rotation;
    private int _mirror;
    private bool _isChanged;

    internal PlacementScene(int pad, UILayer layer) : base(pad, layer)
    {
        BlueprintSession session = BlueprintControls.Of(Minecraft.GetInstance().LocalPlayers[pad]);
        _size = session.Size;
        SchematicPlacement placement = session.Shown;
        BoundingBox bounds = placement.GetBounds(_size);
        _corner = new[] { bounds.X0, bounds.Y0, bounds.Z0 };
        _rotation = Blueprint.GetIndex(placement.Rotation);
        _mirror = Blueprint.GetIndex(placement.Mirror);
        for (int axis = 0; axis < AxisCount; axis++)
        {
            List.AddLabel(FirstLabel + axis, GetAxisTitle(axis));
            List.AddTextInput(axis, "", Write(_corner[axis]));
        }

        List.AddSlider(RotationRow, RotationText, 0, s_rotations.Length - 1, _rotation, true);
        List.AddSlider(MirrorRow, MirrorText, 0, s_mirrors.Length - 1, _mirror, true);
        List.SetFocusId(0);
    }

    protected override string Title => L10N.GetString("arccreate.schematic.exact");

    private string RotationText => GetOption("create.schematic.rotation", s_rotations[_rotation]);

    private string MirrorText => GetOption("create.schematic.mirror", s_mirrors[_mirror]);

    public override int GetSceneType() => SchematicScreens.PlacementId;

    public override void OnListPress(int id)
    {
        if (id < AxisCount)
            TextPrompt.Open(this, PositionKey, Write(_corner[id]), LongestNumber, text => TakeCorner(id, text));
    }

    public override void OnListSlide(int id, int value)
    {
        if (id == RotationRow)
            _rotation = value;
        else
            _mirror = value;
        List.SetLabel(RotationRow, RotationText);
        List.SetLabel(MirrorRow, MirrorText);
        _isChanged = true;
    }

    public override void Destroy()
    {
        if (_isChanged && Minecraft.GetInstance().LocalPlayers[PlayerId] is LocalPlayer player &&
            BlueprintControls.Of(player) is { IsHeld: true } session && session.Size == _size)
        {
            session.Place(SchematicPlacement.At(new BlockPos(_corner[0], _corner[1], _corner[2]), _size,
                Blueprint.GetRotation(_rotation), Blueprint.GetMirror(_mirror)));
            if (session.Tool == SchematicTools.Deploy)
                session.Tool = SchematicTools.Push;
        }

        base.Destroy();
    }

    private void TakeCorner(int axis, string text)
    {
        if (!int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int number))
            return;
        _corner[axis] = Math.Clamp(number, -Furthest, Furthest);
        _isChanged = true;
        List.SetText(axis, Write(_corner[axis]));
    }

    private static string GetAxisTitle(int axis)
    {
        return L10N.GetString(PositionKey) + " " + AxisNames[axis];
    }

    private static string GetOption(string key, string name)
    {
        return L10N.GetString(key) + ": " + L10N.GetString(key + "." + name);
    }

    private static string Write(int number) => number.ToString(CultureInfo.InvariantCulture);
}
