using Arc.Api.Attachments;
using Arc.Api.Util;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Crushing;

internal static class CrushedEntities
{
    private const string PosTag = "Pos";
    private static AttachmentType<ProcessedAt> s_type;

    internal static void Register()
    {
        s_type = AttachmentRegistry.Create<ProcessedAt>(new Identifier(CreateMod.Id, "bypass_crushing_wheel"))
            .Persistent((tag, left) => tag.PutLong(PosTag, left.Pos.CompressBlockPos()),
                tag => new ProcessedAt(BlockPos.DecompressBlockPos(tag.GetLong(PosTag)))).Register();
    }

    internal static void MarkLeaving(Entity entity, BlockPos crusher)
    {
        entity.Attachments().Set(s_type, new ProcessedAt(crusher));
    }

    internal static bool HasJustLeft(Entity entity, BlockPos crusher)
    {
        return entity.Attachments().Get(s_type) is { } left && left.Pos == crusher;
    }
}
