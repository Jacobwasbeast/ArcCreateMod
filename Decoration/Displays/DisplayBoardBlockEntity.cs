using System;
using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Decoration.Displays;

public sealed class DisplayBoardBlockEntity : KineticBlockEntity
{
    private const string ControllerTag = "Controller";
    private const string WidthTag = "XSize";
    private const string HeightTag = "YSize";
    private const string LineTag = "Display";
    private const string LabelTag = "CustomLine";
    private const string ColorTag = "Dye";
    private const int LinesPerBlock = 2;
    private const int LongestSide = 32;
    private const int FarthestController = 64;
    private const int CheckInterval = 10;
    private const float InstantSpeed = 128.0f;
    private const float PixelsPerBlock = 16.0f;
    private const float BorderPixels = 2.0f;
    private const float PixelsPerGap = 4.0f;
    private const float PixelsPerLetter = 3.5f;
    private const float FlapsForFullVolume = 20.0f;
    private const float FlapsForFullHum = 40.0f;
    private const float QuietShare = 0.25f;
    private const float LoudShare = 1.5f;
    private const float ClickVolume = 0.124f;
    private const float ClickPitch = 0.56f;
    private const float HumVolume = 0.35f;
    private const float HumPitch = 1.95f;
    private const float SoundRange = 16.0f;

    private int _untilCheck;
    private bool _isShown;

    public DisplayBoardBlockEntity()
    {
        Lines = MakeLines(1, 1);
    }

    internal bool IsController { get; private set; }
    internal bool IsRunning => IsFastEnough;
    internal int Width { get; private set; } = 1;
    internal int Height { get; private set; } = 1;
    internal DisplayLine[] Lines { get; private set; }

    protected override float MinimumSpeed => KineticSettings.MediumSpeed.Value;

    public override ulong GetType() => CreateDisplays.DisplayBoardType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new DisplayBoardBlockEntity();
        Clone(copy);
        return copy;
    }

    internal int GetLineAt(double y)
    {
        return Math.Clamp((int)Math.Floor(LinesPerBlock * (Pos.Y - y + 1.0)), 0, Lines.Length - 1);
    }

    internal int CountLetters(int gaps) => CountLetters(Width, gaps);

    internal void ShowLabel(int line, string text)
    {
        if (line >= Lines.Length)
            return;
        Lines[line].ShowLabel(text);
        MarkChanged();
    }

    internal void Dye(int line, DyeColor color)
    {
        Lines[line].Color = color == DyeColor.White ? null : color;
        MarkChanged();
    }

    internal void MarkChanged()
    {
        MarkUnsaved();
        RequestSync();
    }

    internal DisplayBoardBlockEntity FindController()
    {
        if (IsController)
            return this;
        BlockState state = GetState();
        if (state.GetBlock() is not DisplayBoardBlock)
            return null;
        Direction left = DisplayBoardBlock.GetLeft(state);
        BlockPos pos = Pos;
        for (int i = 0; i < FarthestController; i++)
        {
            if (DisplayBoardBlock.IsJoinedUp(Level.GetBlockState(pos)))
                pos = pos.Above();
            else if (DisplayBoardBlock.IsTop(Level.GetBlockState(pos.Relative(left))))
                pos = pos.Relative(left);
            else
                return Level.GetBlockEntity(pos) is DisplayBoardBlockEntity { IsController: true } board ? board : null;
        }

        return null;
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved() || _untilCheck-- > 0)
            return;
        _untilCheck = CheckInterval;
        Measure();
    }

    protected override void TickClient()
    {
        base.TickClient();
        if (!IsController || !IsRunning)
            return;
        bool isInstant = Math.Abs(Speed) > InstantSpeed;
        int flaps = 0;
        foreach (DisplayLine line in Lines)
            flaps += line.Tick(isInstant, Level.Random);
        if (flaps > 0)
            PlayFlaps(flaps);
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        Read(tag, _isShown);
        _isShown = true;
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        Write(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag, false);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Write(tag);
        return tag;
    }

    private static DisplayLine[] MakeLines(int width, int height)
    {
        var lines = new DisplayLine[height * LinesPerBlock];
        for (int i = 0; i < lines.Length; i++)
            lines[i] = new DisplayLine(CountLetters(width, 0));
        return lines;
    }

    internal static int CountLetters(int width, int gaps)
    {
        return (int)((width * PixelsPerBlock - BorderPixels - PixelsPerGap * gaps) / PixelsPerLetter);
    }

    private void Measure()
    {
        BlockState state = GetState();
        if (state.GetBlock() is not DisplayBoardBlock)
            return;
        Direction left = DisplayBoardBlock.GetLeft(state);
        bool isController = !DisplayBoardBlock.IsJoinedUp(state) && Level.GetBlockState(Pos.Relative(left)) != state;
        int width = 1;
        int height = 1;
        if (isController)
        {
            Direction right = left.GetOpposite();
            while (width < LongestSide && Level.GetBlockState(Pos.Relative(right, width)) == state)
                width++;
            while (height <= LongestSide &&
                   DisplayBoardBlock.IsJoinedDown(Level.GetBlockState(Pos.Below(height - 1))))
                height++;
        }

        if (isController == IsController && width == Width && height == Height)
            return;
        IsController = isController;
        Resize(width, height);
        MarkChanged();
    }

    private void Resize(int width, int height)
    {
        if (width == Width && height == Height)
            return;
        Width = width;
        Height = height;
        DisplayLine[] before = Lines;
        Lines = MakeLines(width, height);
        for (int i = 0; i < Math.Min(before.Length, Lines.Length); i++)
            Lines[i].Color = before[i].Color;
    }

    private void PlayFlaps(int flaps)
    {
        Direction right = DisplayBoardBlock.GetLeft(GetState()).GetOpposite();
        BlockPos middle = Pos.Relative(right, Width / 2).Below(Height / 2);
        PlaySound(middle, SoundEvents.NoteHat,
            ClickVolume * Math.Clamp(flaps / FlapsForFullVolume, QuietShare, LoudShare), ClickPitch);
        PlaySound(middle, SoundEvents.StoneHit,
            HumVolume * Math.Clamp(flaps / FlapsForFullHum, QuietShare, 1.0f), HumPitch);
    }

    private void PlaySound(BlockPos pos, SoundEvent sound, float volume, float pitch)
    {
        Level.PlayLocalSound(pos.X, pos.Y, pos.Z, sound, SoundSource.Blocks, volume, pitch, false, SoundRange);
    }

    private void Read(CompoundTag tag, bool isSpinning)
    {
        IsController = tag.GetBoolean(ControllerTag);
        Resize(Math.Max(tag.GetInt(WidthTag), 1), Math.Max(tag.GetInt(HeightTag), 1));
        var layouts = new Dictionary<string, BoardStyle[]>();
        for (int i = 0; i < Lines.Length; i++)
        {
            Lines[i].Color = tag.Contains(ColorTag + i) ? DyeColor.ByBlockData[tag.GetInt(ColorTag + i)] : null;
            Lines[i].Load(tag.GetCompound(LineTag + i), tag.GetBoolean(LabelTag + i), isSpinning, layouts);
        }
    }

    private void Write(CompoundTag tag)
    {
        tag.PutBoolean(ControllerTag, IsController);
        tag.PutInt(WidthTag, Width);
        tag.PutInt(HeightTag, Height);
        var layouts = new HashSet<string>();
        for (int i = 0; i < Lines.Length; i++)
        {
            tag.Put(LineTag + i, Lines[i].Save(layouts));
            if (Lines[i].IsManual)
                tag.PutBoolean(LabelTag + i, true);
            if (Lines[i].Color != null)
                tag.PutInt(ColorTag + i, Lines[i].Color.BlockData);
        }
    }
}
