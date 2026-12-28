using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Packages.Ports;

internal sealed class FrogTongue
{
    private const string BoxTag = "AnimatedPackage";
    private const string SendingTag = "Deposit";
    private const string RunTag = "Run";
    private const float Pace = 0.1f;
    private const float Release = 0.5f;
    private const float Vanish = 0.7f;
    private const float Touch = 0.2f;

    private readonly FrogportBlockEntity _port;
    private readonly Chase _progress = new(Pace);
    private int _run;
    private bool _isWaiting;

    internal FrogTongue(FrogportBlockEntity port)
    {
        _port = port;
    }

    internal bool IsMoving { get; private set; }
    internal bool IsBusy => IsMoving || _isWaiting;
    internal bool IsSending { get; private set; }
    internal ItemInstance Box { get; private set; } = ItemInstance.Empty;

    internal float GetProgress(float partialTicks) => _progress.Get(partialTicks);

    internal void Start(ItemInstance box, bool isSending)
    {
        _run++;
        Begin(box, isSending);
        _port.MarkChanged();
    }

    internal bool Tick(bool isClient)
    {
        if (_isWaiting)
        {
            _isWaiting = false;
            Begin(Box, IsSending);
            if (isClient)
                FrogportEffects.ShowStart(_port, IsSending);
        }

        if (!IsMoving)
            return false;
        float before = _progress.Value;
        _progress.Tick(1.0f);
        float value = _progress.Value;
        if (IsSending && isClient && before < Touch && value >= Touch)
            FrogportEffects.PlayTouch(_port);
        if (IsSending && value > (isClient ? Vanish : Release))
            LetGo(isClient);
        if (value < 1.0f)
            return false;
        IsMoving = false;
        _progress.Reset();
        LetGo(isClient);
        return true;
    }

    internal ItemInstance TakeBox()
    {
        ItemInstance box = Box;
        Box = ItemInstance.Empty;
        return box;
    }

    internal void Load(CompoundTag tag)
    {
        int run = tag.GetInt(RunTag);
        if (!tag.Contains(BoxTag) || run == _run)
            return;
        _run = run;
        Box = new ItemInstance(tag.GetCompound(BoxTag));
        IsSending = tag.GetBoolean(SendingTag);
        _isWaiting = true;
    }

    internal void Save(CompoundTag tag)
    {
        tag.PutInt(RunTag, _run);
        if (Box.IsEmpty())
            return;
        tag.Put(BoxTag, Box.Save(new CompoundTag()));
        tag.PutBoolean(SendingTag, IsSending);
    }

    private void Begin(ItemInstance box, bool isSending)
    {
        Box = box;
        IsSending = isSending;
        IsMoving = true;
        _progress.Reset();
    }

    private void LetGo(bool isClient)
    {
        ItemInstance box = TakeBox();
        if (box.IsEmpty() || isClient)
            return;
        if (IsSending)
            _port.Send(box);
        else
            _port.Swallow(box);
    }
}
