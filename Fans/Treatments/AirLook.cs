using System.Collections.Generic;

namespace ArcCreate.Fans.Treatments;

internal sealed record AirLook(int From, int To, float Alpha, IReadOnlyList<AirSpark> Sparks);
