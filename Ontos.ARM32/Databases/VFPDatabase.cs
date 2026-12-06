namespace Ontos.ARM32.Databases;

internal sealed record VFPDecoderDefinition(ARMGroup Root, BitRange[] KeyBits, VFPGroupDefinition[] Groups);
internal sealed record VFPGroupDefinition(VFPGroup Group, Parameter[] Parameters, Instruction[] Instructions);

internal static partial class InstructionDatabase
{
    internal static readonly VFPDecoderDefinition[] VFPDatabase =
    [
        new VFPDecoderDefinition
        (
            Root: ARMGroup.CoprocDataProcessing,

            KeyBits: [ new BitRange(23, 23), new BitRange(16, 21), new BitRange(6, 8), ],

            Groups:
            [
                new VFPGroupDefinition
                (
                    Group: VFPGroup.RegisterOperation,

                    Parameters:
                    [
                        new Parameter("Opcode", ParameterKind.Templated, [ new BitRange(16, 16), ]),
                        new Parameter("Variant", ParameterKind.Templated, [ new BitRange(7, 7), ]),
                        new Parameter("Double", ParameterKind.Templated, [ new BitRange(8, 8), ]),
                        new Parameter("Fd", ParameterKind.Runtime, [ new BitRange(12, 15), ]),
                        new Parameter("Fm", ParameterKind.Runtime, [ new BitRange(0, 3), ]),
                        new Parameter("D", ParameterKind.Runtime, [ new BitRange(22, 22), ]),
                        new Parameter("M", ParameterKind.Runtime, [ new BitRange(5, 5), ]),
                    ],
                    Instructions:
                    [
                        new Instruction(Name: "vfp_FABSD", Mask: 0x00BF01C0, Expected: 0x00B001C0),
                        new Instruction(Name: "vfp_FABSS", Mask: 0x00BF01C0, Expected: 0x00B000C0),
                        new Instruction(Name: "vfp_FCPYD", Mask: 0x00BF01C0, Expected: 0x00B00140),
                        new Instruction(Name: "vfp_FCPYS", Mask: 0x00BF01C0, Expected: 0x00B00040),
                        new Instruction(Name: "vfp_FNEGD", Mask: 0x00BF01C0, Expected: 0x00B10140),
                        new Instruction(Name: "vfp_FNEGS", Mask: 0x00BF01C0, Expected: 0x00B10040),
                        new Instruction(Name: "vfp_FSQRTD", Mask: 0x00BF01C0, Expected: 0x00B101C0),
                        new Instruction(Name: "vfp_FSQRTS", Mask: 0x00BF01C0, Expected: 0x00B100C0),
                    ]
                ),
                new VFPGroupDefinition
                (
                    Group: VFPGroup.Compare,

                    Parameters:
                    [
                        new Parameter("Zero", ParameterKind.Templated, [ new BitRange(16, 16), ]),
                        new Parameter("Exception", ParameterKind.Templated, [ new BitRange(7, 7), ]),
                        new Parameter("Double", ParameterKind.Templated, [ new BitRange(8, 8), ]),
                        new Parameter("Fd", ParameterKind.Runtime, [ new BitRange(12, 15), ]),
                        new Parameter("Fm", ParameterKind.Runtime, [ new BitRange(0, 3), ]),
                        new Parameter("D", ParameterKind.Runtime, [ new BitRange(22, 22), ]),
                        new Parameter("M", ParameterKind.Runtime, [ new BitRange(5, 5), ]),
                    ],
                    Instructions:
                    [
                        new Instruction(Name: "vfp_FCMPD", Mask: 0x00BF01C0, Expected: 0x00B40140),
                        new Instruction(Name: "vfp_FCMPS", Mask: 0x00BF01C0, Expected: 0x00B40040),
                        new Instruction(Name: "vfp_FCMPED", Mask: 0x00BF01C0, Expected: 0x00B401C0),
                        new Instruction(Name: "vfp_FCMPES", Mask: 0x00BF01C0, Expected: 0x00B400C0),
                        new Instruction(Name: "vfp_FCMPEZD", Mask: 0x00BF01C0, Expected: 0x00B501C0),
                        new Instruction(Name: "vfp_FCMPEZS", Mask: 0x00BF01C0, Expected: 0x00B500C0),
                        new Instruction(Name: "vfp_FCMPZD", Mask: 0x00BF01C0, Expected: 0x00B50140),
                        new Instruction(Name: "vfp_FCMPZS", Mask: 0x00BF01C0, Expected: 0x00B50040),
                    ]
                ),
                new VFPGroupDefinition
                (
                    Group: VFPGroup.FormatConversion,

                    Parameters:
                    [
                        new Parameter("Opcode", ParameterKind.Templated, [ new BitRange(16, 19), ]),
                        new Parameter("Variant", ParameterKind.Templated, [ new BitRange(7, 7), ]),
                        new Parameter("Double", ParameterKind.Templated, [ new BitRange(8, 8), ]),
                        new Parameter("Fd", ParameterKind.Runtime, [ new BitRange(12, 15), ]),
                        new Parameter("Fm", ParameterKind.Runtime, [ new BitRange(0, 3), ]),
                        new Parameter("D", ParameterKind.Runtime, [ new BitRange(22, 22), ]),
                        new Parameter("M", ParameterKind.Runtime, [ new BitRange(5, 5), ]),
                    ],
                    Instructions:
                    [
                        new Instruction(Name: "vfp_FCVTDS", Mask: 0x00BF01C0, Expected: 0x00B700C0),
                        new Instruction(Name: "vfp_FCVTSD", Mask: 0x00BF01C0, Expected: 0x00B701C0),
                        new Instruction(Name: "vfp_FSITOD", Mask: 0x00BF01C0, Expected: 0x00B801C0),
                        new Instruction(Name: "vfp_FSITOS", Mask: 0x00BF01C0, Expected: 0x00B800C0),
                        new Instruction(Name: "vfp_FUITOD", Mask: 0x00BF01C0, Expected: 0x00B80140),
                        new Instruction(Name: "vfp_FUITOS", Mask: 0x00BF01C0, Expected: 0x00B80040),
                        new Instruction(Name: "vfp_FTOSID", Mask: 0x00BF0140, Expected: 0x00BD0140),
                        new Instruction(Name: "vfp_FTOSIS", Mask: 0x00BF0140, Expected: 0x00BD0040),
                        new Instruction(Name: "vfp_FTOUID", Mask: 0x00BF0140, Expected: 0x00BC0140),
                        new Instruction(Name: "vfp_FTOUIS", Mask: 0x00BF0140, Expected: 0x00BC0040),
                    ]
                ),
                new VFPGroupDefinition
                (
                    Group: VFPGroup.BinaryArithmetic,

                    Parameters:
                    [
                        new Parameter("Opcode", ParameterKind.Templated, [ new BitRange(23, 23), new BitRange(20, 21), new BitRange(6, 6), ]),
                        new Parameter("Double", ParameterKind.Templated, [ new BitRange(8, 8), ]),
                        new Parameter("Fn", ParameterKind.Runtime, [ new BitRange(16, 19), ]),
                        new Parameter("Fd", ParameterKind.Runtime, [ new BitRange(12, 15), ]),
                        new Parameter("Fm", ParameterKind.Runtime, [ new BitRange(0, 3), ]),
                        new Parameter("D", ParameterKind.Runtime, [ new BitRange(22, 22), ]),
                        new Parameter("N", ParameterKind.Runtime, [ new BitRange(7, 7), ]),
                        new Parameter("M", ParameterKind.Runtime, [ new BitRange(5, 5), ]),
                    ],
                    Instructions:
                    [
                        new Instruction(Name: "vfp_FADDD", Mask: 0x00B001C0, Expected: 0x00300100),
                        new Instruction(Name: "vfp_FDIVD", Mask: 0x00B001C0, Expected: 0x00800100),
                        new Instruction(Name: "vfp_FMACD", Mask: 0x00B001C0, Expected: 0x00000100),
                        new Instruction(Name: "vfp_FMSCD", Mask: 0x00B001C0, Expected: 0x00100100),
                        new Instruction(Name: "vfp_FMULD", Mask: 0x00B001C0, Expected: 0x00200100),
                        new Instruction(Name: "vfp_FNMACD", Mask: 0x00B001C0, Expected: 0x00000140),
                        new Instruction(Name: "vfp_FNMSCD", Mask: 0x00B001C0, Expected: 0x00100140),
                        new Instruction(Name: "vfp_FNMULD", Mask: 0x00B001C0, Expected: 0x00200140),
                        new Instruction(Name: "vfp_FSUBD", Mask: 0x00B001C0, Expected: 0x00300140),
                        new Instruction(Name: "vfp_FADDS", Mask: 0x00B00140, Expected: 0x00300000),
                        new Instruction(Name: "vfp_FDIVS", Mask: 0x00B00140, Expected: 0x00800000),
                        new Instruction(Name: "vfp_FMACS", Mask: 0x00B00140, Expected: 0x00000000),
                        new Instruction(Name: "vfp_FMSCS", Mask: 0x00B00140, Expected: 0x00100000),
                        new Instruction(Name: "vfp_FMULS", Mask: 0x00B00140, Expected: 0x00200000),
                        new Instruction(Name: "vfp_FNMACS", Mask: 0x00B00140, Expected: 0x00000040),
                        new Instruction(Name: "vfp_FNMSCS", Mask: 0x00B00140, Expected: 0x00100040),
                        new Instruction(Name: "vfp_FNMULS", Mask: 0x00B00140, Expected: 0x00200040),
                        new Instruction(Name: "vfp_FSUBS", Mask: 0x00B00140, Expected: 0x00300040),
                    ]
                ),
            ]
        ),
        new VFPDecoderDefinition
        (
            Root: ARMGroup.CoprocLoadStore,

            KeyBits: [ new BitRange(23, 24), new BitRange(20, 21), new BitRange(8, 8), ],

            Groups:
            [
                new VFPGroupDefinition
                (
                    Group: VFPGroup.SingleDataTransfer,

                    Parameters:
                    [
                        new Parameter("AddOffset", ParameterKind.Templated, [ new BitRange(23, 23), ]),
                        new Parameter("Load", ParameterKind.Templated, [ new BitRange(20, 20), ]),
                        new Parameter("Double", ParameterKind.Templated, [ new BitRange(8, 8), ]),
                        new Parameter("Rn", ParameterKind.Runtime, [ new BitRange(16, 19), ]),
                        new Parameter("Fd", ParameterKind.Runtime, [ new BitRange(12, 15), ]),
                        new Parameter("D", ParameterKind.Runtime, [ new BitRange(22, 22), ]),
                        new Parameter("Offset", ParameterKind.Runtime, [ new BitRange(0, 7), ]),
                    ],
                    Instructions:
                    [
                        new Instruction(Name: "vfp_FLDD", Mask: 0x01300100, Expected: 0x01100100),
                        new Instruction(Name: "vfp_FLDS", Mask: 0x01300100, Expected: 0x01100000),
                        new Instruction(Name: "vfp_FSTD", Mask: 0x01300100, Expected: 0x01000100),
                        new Instruction(Name: "vfp_FSTS", Mask: 0x01300100, Expected: 0x01000000),
                    ]
                ),
                new VFPGroupDefinition
                (
                    Group: VFPGroup.BlockDataTransfer,

                    Parameters:
                    [
                        new Parameter("PreIndexed", ParameterKind.Templated, [ new BitRange(24, 24), ]),
                        new Parameter("AddOffset", ParameterKind.Templated, [ new BitRange(23, 23), ]),
                        new Parameter("Writeback", ParameterKind.Templated, [ new BitRange(21, 21), ]),
                        new Parameter("Load", ParameterKind.Templated, [ new BitRange(20, 20), ]),
                        new Parameter("Double", ParameterKind.Templated, [ new BitRange(8, 8), ]),
                        new Parameter("Rn", ParameterKind.Runtime, [ new BitRange(16, 19), ]),
                        new Parameter("Fd", ParameterKind.Runtime, [ new BitRange(12, 15), ]),
                        new Parameter("D", ParameterKind.Runtime, [ new BitRange(22, 22), ]),
                        new Parameter("Count", ParameterKind.Runtime, [ new BitRange(0, 7), ]),
                    ],
                    Instructions:
                    [
                        new Instruction(Name: "vfp_FLDMD", Mask: 0x00100100, Expected: 0x00100100),
                        new Instruction(Name: "vfp_FLDMS", Mask: 0x00100100, Expected: 0x00100000),
                        // Shares its key slot with vfp_FLDMD; told apart by the handler.
                        new Instruction(Name: "vfp_FLDMX", Mask: 0x00100100, Expected: 0x00100100),
                        new Instruction(Name: "vfp_FSTMD", Mask: 0x00100100, Expected: 0x00000100),
                        new Instruction(Name: "vfp_FSTMS", Mask: 0x00100100, Expected: 0x00000000),
                        // Shares its key slot with vfp_FSTMD; told apart by the handler.
                        new Instruction(Name: "vfp_FSTMX", Mask: 0x00100100, Expected: 0x00000100),
                    ]
                ),
            ]
        ),
        new VFPDecoderDefinition
        (
            Root: ARMGroup.CoprocSingleRegisterTransfer,

            KeyBits: [ new BitRange(23, 23), new BitRange(20, 21), new BitRange(8, 8), ],

            Groups:
            [
                new VFPGroupDefinition
                (
                    Group: VFPGroup.SystemRegisterTransfer,

                    Parameters:
                    [
                        new Parameter("Direction", ParameterKind.Templated, [ new BitRange(20, 20), ]),
                        new Parameter("SysReg", ParameterKind.Runtime, [ new BitRange(16, 19), ]),
                        new Parameter("Rt", ParameterKind.Runtime, [ new BitRange(12, 15), ]),
                    ],
                    Instructions:
                    [
                        new Instruction(Name: "vfp_FMRX", Mask: 0x00B00100, Expected: 0x00B00000),
                        // Shares its key slot with vfp_FMRX; told apart by the handler.
                        new Instruction(Name: "vfp_FMSTAT", Mask: 0x00B00100, Expected: 0x00B00000),
                        new Instruction(Name: "vfp_FMXR", Mask: 0x00B00100, Expected: 0x00A00000),
                    ]
                ),
                new VFPGroupDefinition
                (
                    Group: VFPGroup.SingleRegisterTransfer,

                    Parameters:
                    [
                        new Parameter("High", ParameterKind.Templated, [ new BitRange(21, 21), ]),
                        new Parameter("Direction", ParameterKind.Templated, [ new BitRange(20, 20), ]),
                        new Parameter("Double", ParameterKind.Templated, [ new BitRange(8, 8), ]),
                        new Parameter("Fn", ParameterKind.Runtime, [ new BitRange(16, 19), ]),
                        new Parameter("Rt", ParameterKind.Runtime, [ new BitRange(12, 15), ]),
                        new Parameter("N", ParameterKind.Runtime, [ new BitRange(7, 7), ]),
                    ],
                    Instructions:
                    [
                        new Instruction(Name: "vfp_FMDHR", Mask: 0x00B00100, Expected: 0x00200100),
                        new Instruction(Name: "vfp_FMDLR", Mask: 0x00B00100, Expected: 0x00000100),
                        new Instruction(Name: "vfp_FMRDH", Mask: 0x00B00100, Expected: 0x00300100),
                        new Instruction(Name: "vfp_FMRDL", Mask: 0x00B00100, Expected: 0x00100100),
                        new Instruction(Name: "vfp_FMRS", Mask: 0x00B00100, Expected: 0x00100000),
                        new Instruction(Name: "vfp_FMSR", Mask: 0x00B00100, Expected: 0x00000000),
                    ]
                ),
            ]
        ),
        new VFPDecoderDefinition
        (
            Root: ARMGroup.CoprocDualRegisterTransfer,

            KeyBits: [ new BitRange(20, 20), new BitRange(8, 8), ],

            Groups:
            [
                new VFPGroupDefinition
                (
                    Group: VFPGroup.DualRegisterTransfer,

                    Parameters:
                    [
                        new Parameter("Direction", ParameterKind.Templated, [ new BitRange(20, 20), ]),
                        new Parameter("Double", ParameterKind.Templated, [ new BitRange(8, 8), ]),
                        new Parameter("Rt2", ParameterKind.Runtime, [ new BitRange(16, 19), ]),
                        new Parameter("Rt", ParameterKind.Runtime, [ new BitRange(12, 15), ]),
                        new Parameter("M", ParameterKind.Runtime, [ new BitRange(5, 5), ]),
                        new Parameter("Fm", ParameterKind.Runtime, [ new BitRange(0, 3), ]),
                    ],
                    Instructions:
                    [
                        new Instruction(Name: "vfp_FMDRR", Mask: 0x00100100, Expected: 0x00000100),
                        new Instruction(Name: "vfp_FMRRD", Mask: 0x00100100, Expected: 0x00100100),
                        new Instruction(Name: "vfp_FMRRS", Mask: 0x00100100, Expected: 0x00100000),
                        new Instruction(Name: "vfp_FMSRR", Mask: 0x00100100, Expected: 0x00000000),
                    ]
                ),
            ]
        ),
    ];
}

internal enum VFPGroup
{
    RegisterOperation,
    Compare,
    FormatConversion,
    BinaryArithmetic,
    SingleDataTransfer,
    BlockDataTransfer,
    SystemRegisterTransfer,
    SingleRegisterTransfer,
    DualRegisterTransfer
}