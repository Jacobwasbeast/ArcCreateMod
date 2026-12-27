using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Levels;

namespace ArcCreate.Packages.Packagers;

public sealed class RepackagerBlock : PackagerBlock
{
    public RepackagerBlock() : base(Facing, Powered)
    {
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreatePackages.RepackagerType.Instantiate();
}
