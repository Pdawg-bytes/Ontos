using System;
using Ontos.ARM32.Setup;
using Ontos.ARM32.Parsing;
using Ontos.ARM32.Databases;
using Ontos.Generators.Core.Utilities;

namespace Ontos.ARM32.Emission;

internal static class VFPEmitter
{
    private static string Name(ARMGroup root) => root switch
    {
        ARMGroup.CoprocDataProcessing         => "DataProcessing",
        ARMGroup.CoprocLoadStore              => "LoadStore",
        ARMGroup.CoprocSingleRegisterTransfer => "SingleRegisterTransfer",
        ARMGroup.CoprocDualRegisterTransfer   => "DualRegisterTransfer",
        _ => throw new ArgumentOutOfRangeException(nameof(root))
    };

    internal static void EmitBody(SourceBuilder sb, TargetModel model, VFPOutput output)
    {
        string self         = model.SelfName;
        string delegateType = $"delegate* managed<{self}, uint, void>";

        foreach (var root in output.Roots)
        {
            string name = Name(root.Definition.Root);
            string key  = OperandEmitter.FromOpcode(root.Definition.KeyBits, "opcode");

            sb.Line();
            sb.Line($"private readonly nint[] __vfp{name} = __OntosVFPLUT.{name};");

            sb.Line(DecoderEmitter.Inline);
            sb.OpenBlock($"public unsafe void DispatchVFPv2{name}(uint opcode)");
            sb.Line("uint coprocID = (opcode >> 8) & 0xF;");

            sb.OpenBlock("if (coprocID != 10 && coprocID != 11)");
            sb.Line($"VFP_{root.Definition.Root}_Undefined(opcode);");
            sb.Line("return;");
            sb.CloseBlock();

            DecoderEmitter.EmitLUTInvocation(sb, key, $"__vfp{name}", delegateType);
            sb.CloseBlock();
        }

        sb.Line();
        sb.OpenBlock("private static unsafe class __OntosVFPLUT");
        foreach (var root in output.Roots)
        {
            DecoderEmitter.EmitLUT(sb, Name(root.Definition.Root), self, delegateType, "uint", root.Table);
            sb.Line();
        }
        sb.CloseBlock();
    }

    internal static void EmitWrappers(SourceBuilder sb, string self, VFPOutput output)
    {
        foreach (var root in output.Roots)
        {
            sb.Line(DecoderEmitter.Inline);
            sb.Line($"public static void VFP_{root.Definition.Root}_Undefined({self} t, uint opcode) => t.VFP_{root.Definition.Root}_Undefined(opcode);");
            foreach (var definition in root.Definition.Groups)
            {
                GroupInfo group = GroupCatalog.Find(InstructionSet.VFP, definition.Group.ToString());
                DecoderEmitter.EmitOpcodeWrapper(sb, group, self, "uint");
            }
        }
    }
}