using ArcCreate.Notices;
using ArcCreate.Schematics.Blueprints;
using ArcCreate.Schematics.Files;
using ConsolesForever.Core;
using ConsolesForever.Server.Players;

namespace ArcCreate.Schematics.Templates;

internal sealed class CaptureJob
{
    private readonly ServerPlayer _player;
    private readonly string _title;
    private readonly SchematicExport _export;

    internal CaptureJob(ServerPlayer player, string title, BoundingBox area)
    {
        _player = player;
        _title = title;
        _export = new SchematicExport(player.Level, area);
    }

    internal bool Advance()
    {
        if (_player.Removed)
            return true;
        if (!_export.Advance())
            return false;
        Give(_export.File);
        return true;
    }

    private void Give(byte[] file)
    {
        if (file.Length == 0 || file.Length > SchematicLimits.LargestFile || !QuillItem.IsHeldBy(_player))
        {
            PlayerNotice.Tell(_player, CaptureJobs.FailedKey);
            return;
        }

        string owner = _player.GetUUID();
        string name = SchematicNames.MakeUnique(_title, SchematicFolder.UploadedBy(owner).List());
        SchematicKey key = ServerSchematics.Keep(owner, name, file);
        _player.SetItemInHand(InteractionHand.MainHand, Blueprint.Of(key, _export.Size).MakeItem());
    }
}
