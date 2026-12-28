using System.Collections.Generic;

namespace ArcCreate.Settings;

internal interface INumberedGroup : INumbered
{
    void CollectGroup(List<INumbered> group);
}
