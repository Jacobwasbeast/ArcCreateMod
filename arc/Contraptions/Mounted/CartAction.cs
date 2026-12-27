using System;

namespace ArcCreate.Contraptions.Mounted;

[Flags]
internal enum CartAction
{
    None = 0,
    Assemble = 1,
    Disassemble = 2,
    Accelerate = 4,
    Push = 8,
    Brake = 16
}
