using System;
using Arc.Api.Client.Networking;
using ArcCreate.Equipment.Toolboxes;
using ArcCreate.Rendering;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Platform;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

internal sealed class ToolbeltScene : UILegacyScene
{
    private const int TapTicks = 8;
    private const float FadeTicks = 10.0f;
    private const float LineHeight = 11.0f;
    private const float StickReach = 0.5f;
    private const uint White = 0xFFFFFFFF;
    private const uint Gold = 0xFFFFAA00;
    private const string DepositPrompt = "tooltip.arccreate.return_items";
    private const string UnequipPrompt = "tooltip.arccreate.unequip";
    private const string DetachPrompt = "tooltip.arccreate.detach";

    private static readonly GuiRegion s_depositIcon = GuiSheet.GetIcon(11, 3);
    private static readonly GuiRegion s_unequipIcon = GuiSheet.GetIcon(8, 4);
    private static readonly GuiRegion s_detachIcon = GuiSheet.GetIcon(8, 10);

    private readonly ToolbeltPainter _painter = new();
    private readonly ToolbeltRequest _request;
    private ToolboxBlockEntity _toolbox;
    private bool _isLinked;
    private bool _isKeyHeld;
    private int _selected = ToolbeltWheel.None;
    private int _ticks;

    internal ToolbeltScene(int pad, UILayer layer, ToolbeltRequest request) : base(pad, layer)
    {
        _request = request;
        _isLinked = request.Linked != null;
        _toolbox = request.Linked ?? (request.Toolboxes.Count == 1 ? request.Toolboxes[0] : null);
        _isKeyHeld = C4JInput.Instance.UsesKeyboard(pad);
        if (request.IsLost)
            _selected = ToolbeltWheel.Middle;
    }

    private bool IsPointed => C4JInput.Instance.UsesKeyboard(PlayerId) || C4JInput.Instance.UsesTouch(PlayerId);

    private LocalPlayer Player => Minecraft.GetInstance().LocalPlayers[PlayerId];

    public override int GetSceneType() => CreateScreens.ToolbeltId;

    public override void Tick()
    {
        base.Tick();
        _ticks++;
        if (Player == null || _toolbox != null && _toolbox.IsRemoved())
        {
            NavigateBack();
            return;
        }

        if (!HasFocus(PlayerId))
            return;
        if (!IsPointed)
            FollowStick();
        if (!_isKeyHeld || ToolbeltKey.IsHeld(PlayerId))
            return;
        _isKeyHeld = false;
        if (_ticks <= TapTicks)
            return;
        if (IsUsable(_selected) && (_toolbox != null || _selected >= ToolbeltWheel.Places))
            Choose(_selected);
        else
            NavigateBack();
    }

    public override void UpdateTooltips()
    {
        ConsoleUIController.Instance.SetTooltips((uint)PlayerId,
            IsUsable(_selected) ? StringId.TooltipsSelect : null, StringId.TooltipsBack,
            _request.IsLost ? null : DepositPrompt,
            _request.IsLost ? DetachPrompt : _isLinked ? UnequipPrompt : null, null, null, null, null, null, null,
            null, null, null, null, null, null, false, false);
    }

    public override void Back()
    {
        if (_toolbox == null || _isLinked || _request.Toolboxes.Count < 2)
        {
            NavigateBack();
            return;
        }

        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIBack);
        Show(null);
    }

    public override bool HandleAction(int action, bool repeat, bool pressed, ref bool handled)
    {
        var id = (ControllerActionId)action;
        int direction = id switch
        {
            ControllerActionId.MenuUp => 1,
            ControllerActionId.MenuRight => 3,
            ControllerActionId.MenuDown => 5,
            ControllerActionId.MenuLeft => 7,
            _ => ToolbeltWheel.None
        };
        int place = id switch
        {
            ControllerActionId.MenuOk => _selected,
            ControllerActionId.MenuX => ToolbeltWheel.Deposit,
            ControllerActionId.MenuY => ToolbeltWheel.Middle,
            _ => ToolbeltWheel.None
        };
        if (direction >= 0 && (pressed || repeat) && !_request.IsLost)
            StepTowards(direction);
        else if (place >= 0 && pressed && !repeat)
            Choose(place);
        return handled = true;
    }

    public override bool PointerOnControl(float x, float y) => FindAt(x, y) >= 0;

    public override void PointerMoved(float x, float y) => Select(FindAt(x, y));

    public override void PointerPressed(float x, float y)
    {
        Select(FindAt(x, y));
        Choose(_selected);
    }

    public override void PointerHeld(float x, float y)
    {
    }

    public override void PointerReleased()
    {
    }

    public override void PointerBack()
    {
        if (_isLinked && _selected == ToolbeltWheel.Middle && _request.Toolboxes.Count > 1)
        {
            SendUnequip();
            Show(null);
        }
        else
            Back();
    }

    public override void PointerWheel(int steps)
    {
        if (!_request.IsLost)
            Step(_selected, -Math.Sign(steps));
    }

    public override void Draw(MenuPainter painter)
    {
        float fade = Math.Clamp((_ticks + Minecraft.GetInstance().Timer.RenderPartialTicks) / FadeTicks, 0.0f, 1.0f);
        var wheel = new ToolbeltWheel(Frame);
        ToolbeltPainter.DrawDim(painter, Frame, fade);
        if (_request.IsLost)
            DrawLost(painter, wheel, fade);
        else
            DrawChoices(painter, wheel, fade);
        if (GetTip() is not { } tip)
            return;
        bool isAction = _selected >= ToolbeltWheel.Places;
        DrawLine(painter, tip, wheel.X, wheel.TipY + (_request.IsLost ? LineHeight : 0.0f),
            MenuPainter.WithAlpha(isAction ? Gold : White, fade));
    }

    private static void DrawLine(MenuPainter painter, string text, float x, float y, uint colour)
    {
        painter.Centred(text, (int)x, (int)y, colour, true);
    }

    private void DrawLost(MenuPainter painter, ToolbeltWheel wheel, float fade)
    {
        (float x, float y) = wheel.GetPlace(1, fade);
        _painter.DrawItem(painter, CreateToolboxes.BrownToolbox, wheel.X, wheel.Y, wheel.Scale, false, false);
        ToolbeltPainter.DrawIcon(painter, s_detachIcon, x, y, wheel.Scale, _selected == ToolbeltWheel.Middle);
        DrawLine(painter, L10N.GetString("create.toolbox.outOfRange"), wheel.X, wheel.TipY,
            MenuPainter.WithAlpha(White, fade));
    }

    private void DrawChoices(MenuPainter painter, ToolbeltWheel wheel, float fade)
    {
        float slide = (1.0f - fade) * (1.0f - fade) * 5.0f;
        ToolbeltPainter.DrawIcon(painter, s_depositIcon,
            wheel.X + (ToolbeltWheel.DepositDistance - slide) * wheel.Scale, wheel.Y, wheel.Scale,
            _selected == ToolbeltWheel.Deposit);
        for (int place = 0; place < ToolbeltWheel.Places; place++)
        {
            (float x, float y) = wheel.GetPlace(place, fade);
            ItemInstance item = GetItem(place);
            if (item.IsEmpty())
                ToolbeltPainter.DrawEmpty(painter, x, y, wheel.Scale);
            else
                _painter.DrawItem(painter, item, x, y, wheel.Scale, IsUsable(place), _selected == place);
        }

        if (_isLinked)
            ToolbeltPainter.DrawIcon(painter, s_unequipIcon, wheel.X, wheel.Y, wheel.Scale,
                _selected == ToolbeltWheel.Middle);
    }

    private ItemInstance GetItem(int place)
    {
        if (_toolbox != null)
            return _toolbox.Inventory.GetFilter(place);
        return place < _request.Toolboxes.Count
            ? CreateToolboxes.GetIcon(_request.Toolboxes[place].Shell)
            : ItemInstance.Empty;
    }

    private string GetTip()
    {
        if (!IsUsable(_selected))
            return null;
        return _selected switch
        {
            ToolbeltWheel.Deposit => L10N.GetString("create.toolbox." +
                                                    (_toolbox == null ? "depositAll" : "depositBox")),
            ToolbeltWheel.Middle when _request.IsLost => L10N.GetString("create.toolbox.detach"),
            ToolbeltWheel.Middle => L10N.GetString("create.toolbox.unequip").Replace("%1$s",
                Player.Inventory.GetSelected().GetHoverName(), StringComparison.Ordinal),
            _ => _toolbox == null ? _request.Toolboxes[_selected].DisplayName : GetItem(_selected).GetHoverName()
        };
    }

    private bool IsUsable(int place)
    {
        return place switch
        {
            ToolbeltWheel.None => false,
            ToolbeltWheel.Middle => _request.IsLost || _isLinked,
            ToolbeltWheel.Deposit => !_request.IsLost,
            _ when _request.IsLost => false,
            _ => _toolbox == null ? place < _request.Toolboxes.Count : _toolbox.Inventory.HasItems(place)
        };
    }

    private int FindAt(float x, float y)
    {
        var wheel = new ToolbeltWheel(Frame);
        if (_request.IsLost)
            return wheel.IsOnDetach(x, y) ? ToolbeltWheel.Middle : ToolbeltWheel.None;
        int place = wheel.FindAt(x, y, _isLinked);
        return IsUsable(place) ? place : ToolbeltWheel.None;
    }

    private void FollowStick()
    {
        float x = C4JInput.Instance.GetJoypadStickRX(PlayerId, false);
        float y = -C4JInput.Instance.GetJoypadStickRY(PlayerId, false);
        if (_request.IsLost || x * x + y * y < StickReach * StickReach)
            return;
        int place = ToolbeltWheel.FindPlace(x, y);
        if (IsUsable(place))
            Select(place);
    }

    private void StepTowards(int direction)
    {
        if (_selected is < 0 or >= ToolbeltWheel.Places)
        {
            Step(direction - 1, 1);
            return;
        }

        int turn = (direction - _selected + ToolbeltWheel.Places) % ToolbeltWheel.Places;
        if (turn != 0)
            Step(_selected, turn <= ToolbeltWheel.Places / 2 ? 1 : -1);
    }

    private void Step(int from, int step)
    {
        int place = from is < 0 or >= ToolbeltWheel.Places ? 0 : from;
        for (int i = 0; i < ToolbeltWheel.Places; i++)
        {
            place = (place + step + ToolbeltWheel.Places) % ToolbeltWheel.Places;
            if (!IsUsable(place))
                continue;
            Select(place);
            return;
        }
    }

    private void Select(int place)
    {
        if (_selected == place)
            return;
        _selected = place;
        if (place >= 0)
            ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIFocus);
        UpdateTooltips();
    }

    private void Show(ToolboxBlockEntity toolbox)
    {
        _toolbox = toolbox;
        _isLinked = false;
        _selected = ToolbeltWheel.None;
        _ticks = 0;
        UpdateTooltips();
    }

    private void Choose(int place)
    {
        if (!IsUsable(place))
            return;
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIPress);
        if (place < ToolbeltWheel.Places && _toolbox == null)
        {
            Show(_request.Toolboxes[place]);
            return;
        }

        if (place == ToolbeltWheel.Middle)
            SendUnequip();
        else if (place == ToolbeltWheel.Deposit)
            SendDeposit();
        else
            ClientPlayNetworking.Send(Player.PacketListener, ToolboxChannel.Equip,
                ToolboxChannel.WriteEquip(_toolbox.Pos, place, Player.Inventory.Selected));
        Close();
    }

    private void SendUnequip()
    {
        ClientPlayNetworking.Send(Player.PacketListener, ToolboxChannel.Unequip,
            ToolboxChannel.WriteUnequip(Player.Inventory.Selected));
    }

    private void SendDeposit()
    {
        foreach (ToolboxBlockEntity toolbox in _request.Toolboxes)
            if (_toolbox == null || _toolbox == toolbox)
                ClientPlayNetworking.Send(Player.PacketListener, ToolboxChannel.Deposit,
                    ToolboxChannel.WriteDeposit(toolbox.Pos));
    }

    private void Close()
    {
        ConsoleUIController.Instance.NavigateBack(PlayerId, false, UISceneId.None, UILayerId.Count);
    }
}
