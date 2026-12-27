using System;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions;

internal interface IContraptionPicture : IDisposable
{
    BlockEntity Find(BlockPos local);

    void Reload(MovedBlock block);
}
