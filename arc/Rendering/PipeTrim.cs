using System;

namespace ArcCreate.Rendering;

[Flags]
internal enum PipeTrim
{
    None = 0,
    Connection = 1,
    Connector = 2,
    Rim = 4,
    Drain = 8
}
