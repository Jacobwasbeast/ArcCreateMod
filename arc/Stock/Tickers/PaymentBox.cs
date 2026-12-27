using System;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Stock.Tickers;

internal sealed class PaymentBox : SimpleContainer
{
    internal const int Slots = 27;

    private readonly Action _onChanged;

    internal PaymentBox(Action onChanged) : base("", Slots)
    {
        _onChanged = onChanged;
    }

    public override void SetChanged()
    {
        base.SetChanged();
        _onChanged();
    }
}
