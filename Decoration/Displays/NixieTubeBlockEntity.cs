using System.Globalization;
using Arc.Api.BlockEntities;
using ArcCreate.Redstone.DisplayLinks;
using ArcCreate.Trains.Signals;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Decoration.Displays;

public sealed class NixieTubeBlockEntity : BlockEntity, IBlockEntityClientSerializable
{
    private const int DigitBase = 10;
    private const string TextTag = "CustomText";
    private const string IndexTag = "CustomTextIndex";
    private const string StrengthTag = "RedstoneStrength";
    private const string Blank = " ";

    private string _text;
    private int _index;
    private int _strength;

    internal bool HasText => _text != null;
    internal string FullText => _text ?? _strength.ToString(CultureInfo.InvariantCulture);
    internal string First { get; private set; } = Blank;
    internal string Second { get; private set; } = Blank;

    public override ulong GetType() => CreateDisplays.NixieTubeType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new NixieTubeBlockEntity();
        Clone(copy);
        return copy;
    }

    internal SignalBlockEntity FindSignal(BlockState state)
    {
        BlockPos pos = Pos.Relative(NixieTubeBlock.OutwardOf(state).GetOpposite());
        return Level.GetBlockEntity(pos) as SignalBlockEntity;
    }

    internal void ShowText(string text, int index)
    {
        if (_text != text || _index != index)
            Show(text, index, _strength);
    }

    internal void ShowSignal(int strength)
    {
        if (HasText || _strength != strength || First == Blank)
            Show(null, 0, strength);
    }

    internal void CopyShown(NixieTubeBlockEntity other) => Show(other._text, other._index, other._strength);

    public void FromClientTag(CompoundTag tag) => Read(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Write(tag);
        return tag;
    }

    private void Show(string text, int index, int strength)
    {
        Set(text, index, strength);
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
        DisplayLinkBlock.Notify(Level, Pos);
    }

    private void Set(string text, int index, int strength)
    {
        _text = text;
        _index = index;
        _strength = strength;
        First = text == null ? (strength / DigitBase).ToString() : GetLetter(index * 2);
        Second = text == null ? (strength % DigitBase).ToString() : GetLetter(index * 2 + 1);
    }

    private string GetLetter(int at) => at < _text.Length ? _text.Substring(at, 1) : Blank;

    private void Read(CompoundTag tag)
    {
        Set(tag.Contains(TextTag) ? tag.GetString(TextTag) : null, tag.GetInt(IndexTag), tag.GetInt(StrengthTag));
    }

    private void Write(CompoundTag tag)
    {
        tag.PutInt(StrengthTag, _strength);
        if (!HasText)
            return;
        tag.PutString(TextTag, _text);
        tag.PutInt(IndexTag, _index);
    }
}
