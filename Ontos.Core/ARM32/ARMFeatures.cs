using System;

namespace Ontos.Core.ARM32;

[Flags]
public enum ARMFeatures : uint
{
    None  = 0,
    VFPv2 = 1 << 0,
}