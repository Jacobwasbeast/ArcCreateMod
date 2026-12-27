using System.Collections.Generic;

namespace ArcCreate.Ponder.Elements;

internal sealed class SceneOutlines
{
    private readonly List<SceneOutline> _all = new();

    internal IReadOnlyList<SceneOutline> All => _all;

    internal SceneOutline Get(object slot)
    {
        foreach (SceneOutline outline in _all)
            if (outline.Slot.Equals(slot))
                return outline;
        var made = new SceneOutline(slot);
        _all.Add(made);
        return made;
    }

    internal void Tick()
    {
        for (int i = _all.Count - 1; i >= 0; i--)
        {
            _all[i].Tick();
            if (_all[i].IsGone)
                _all.RemoveAt(i);
        }
    }
}
