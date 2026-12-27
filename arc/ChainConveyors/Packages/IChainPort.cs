using ConsolesForever.Items;

namespace ArcCreate.ChainConveyors.Packages;

internal interface IChainPort
{
    bool Catch(ItemInstance box);

    void Expect();
}
