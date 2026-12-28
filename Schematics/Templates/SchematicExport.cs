using System;
using System.Threading.Tasks;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Schematics.Templates;

internal sealed class SchematicExport
{
    private readonly SchematicCapture _capture;
    private Task<byte[]> _writing;

    internal SchematicExport(Level level, BoundingBox area)
    {
        Size = new BlockPos(area.GetXSpan(), area.GetYSpan(), area.GetZSpan());
        _capture = new SchematicCapture(level, area);
    }

    internal BlockPos Size { get; }
    internal byte[] File => _writing.IsCompletedSuccessfully ? _writing.Result : Array.Empty<byte>();

    internal bool Advance()
    {
        if (_writing != null)
            return _writing.IsCompleted;
        if (!_capture.Advance())
            return false;
        SchematicTemplate template = _capture.Finish();
        _writing = Task.Run(() => SchematicWriter.Write(template));
        return false;
    }
}
