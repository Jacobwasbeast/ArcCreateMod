using System;
using Arc.Api.Client.Rendering;
using ArcCreate.Contraptions;
using ArcCreate.Equipment.Goggles;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Logistics.Filters;
using ArcCreate.Rendering.Contraptions;
using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Equipment;

internal sealed class GoggleView
{
    private const int RefreshInterval = 5;
    private const int WidestLine = 200;
    private const int ShortestLine = 100;
    private const int EdgeRoom = 48;

    private readonly InfoText _text = new();
    private readonly InfoLayout _layout = new();
    private BlockPos? _target;
    private bool _wearsGoggles;
    private bool _showsTrain;
    private int _shownSince;
    private int _refreshedAt;

    internal InfoLayout Find(LocalPlayer player, HitResult hit, HudDrawContext context)
    {
        if (MovedBlockAim.IsAtLostTrain(player))
        {
            ShowTrain(player, context);
            return _layout;
        }

        if (hit is not { Type: HitResultType.Block } ||
            BlockNumbers.FindOpened(player, player.Level, InteractionHand.MainHand, hit) != null ||
            BlockFilters.FindOpened(player, player.Level, InteractionHand.MainHand, hit) != null)
        {
            Forget();
            return null;
        }

        BlockPos pos = hit.AsBlockPos;
        bool wearsGoggles = GogglesItem.IsWorn(player);
        if (_showsTrain || _target != pos || wearsGoggles != _wearsGoggles)
        {
            _target = pos;
            _wearsGoggles = wearsGoggles;
            _showsTrain = false;
            _shownSince = player.TickCount;
            Refresh(player, pos, context);
        }
        else if (Math.Abs(player.TickCount - _refreshedAt) >= RefreshInterval)
        {
            Refresh(player, pos, context);
        }

        return _layout.IsEmpty ? null : _layout;
    }

    internal float GetAge(LocalPlayer player, float partialTicks) => player.TickCount - _shownSince + partialTicks;

    private void ShowTrain(LocalPlayer player, HudDrawContext context)
    {
        if (_showsTrain)
            return;
        _showsTrain = true;
        _target = null;
        _shownSince = player.TickCount;
        _text.Clear();
        _text.AddHint("create.hint.derailed_train");
        Arrange(context);
    }

    private void Forget()
    {
        _target = null;
        _showsTrain = false;
    }

    private void Arrange(HudDrawContext context)
    {
        _layout.Arrange(_text, context.GetPainter(),
            Math.Clamp(context.ScaledWidth / 2 - EdgeRoom, ShortestLine, WidestLine));
    }

    private void Refresh(LocalPlayer player, BlockPos pos, HudDrawContext context)
    {
        bool wasEmpty = _layout.IsEmpty;
        _refreshedAt = player.TickCount;
        _text.Clear();
        Read(player.Level, pos, player.IsSneaking());
        Arrange(context);
        if (wasEmpty)
            _shownSince = player.TickCount;
    }

    private void Read(Level level, BlockPos pos, bool isSneaking)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is IInfoProxy proxy)
            pos = proxy.FindInfoSource(level, pos, state);
        BlockEntity entity = level.GetBlockEntity(pos);
        if (_wearsGoggles && entity is IGoggleInfo known)
            known.AddGoggleInfo(_text);
        _text.Separate();
        (entity as IHoverInfo)?.AddHoverInfo(_text, isSneaking);
        _text.Separate();
        (entity as IAssembler)?.Error?.AddInfo(_text);
        _text.Separate();
        if (_wearsGoggles && state.GetBlock() is IInfoBlock block)
            block.AddGoggleInfo(level, pos, state, _text);
    }
}
