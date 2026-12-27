using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Rendering.Contraptions;

internal readonly record struct RecordedCell(int List, Vector3d Centre, bool IsTranslucent, int Glow);
