using System;
using System.Linq;
using System.Text;
using Ontos.Core.ARM32;
using Ontos.ARM32.Setup;
using Ontos.ARM32.Parsing;
using System.Collections.Immutable;
using Ontos.Generators.Core.Utilities;

namespace Ontos.ARM32.Emission;

internal static class DecoderEmitter
{
    internal const string Inline = "[global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]";

    internal static void EmitBody(SourceBuilder sb, TargetModel model, ImmutableArray<VersionOutput> versions, VFPOutput? vfp)
    {
        string self   = model.SelfName;
        string armT   = $"delegate* managed<{self}, uint, void>";
        string thumbT = $"delegate* managed<{self}, ushort, void>";
        bool multi    = model.Decoders.Length > 1;

        var decoders = model.Decoders
            .Select(d => (Decoder: d, Output: versions.First(p => p.Version == d.Version)))
            .ToArray();

        foreach (var (d, version) in decoders)
        {
            string suffix = multi ? "_" + d.Version : "";

            EmitDispatch(sb, "ARM", suffix, armT, "uint", OperandEmitter.FromOpcode(VersionSetup.ARMKey.Ranges, "opcode"));

            if (version.ARMUnconditional is not null)
                EmitDispatch(sb, "Unconditional", suffix, armT, "uint", OperandEmitter.FromOpcode(VersionSetup.UnconditionalKey.Ranges, "opcode"));

            if (version.Thumb is not null)
                EmitDispatch(sb, "Thumb", suffix, thumbT, "ushort", OperandEmitter.FromOpcode(VersionSetup.ThumbKey.Ranges, "opcode"));
        }

        sb.Line();
        EmitWrappers(sb, model, self, vfp);

        foreach (var (d, version) in decoders)
        {
            string suffix = multi ? "_" + d.Version : "";

            sb.Line();
            sb.OpenBlock($"private static unsafe class __OntosLUT{suffix}");
            EmitLUT(sb, "ARM", self, armT, "uint", version.ARM);

            if (version.ARMUnconditional is not null)
            {
                sb.Line();
                EmitLUT(sb, "Unconditional", self, armT, "uint", version.ARMUnconditional);
            }

            if (version.Thumb is not null)
            {
                sb.Line();
                EmitLUT(sb, "Thumb", self, thumbT, "ushort", version.Thumb);
            }

            sb.CloseBlock();
        }
    }

    private static void EmitDispatch(SourceBuilder sb, string set, string suffix, string delegateT, string opType, string index)
    {
        sb.Line();
        sb.Line($"private readonly nint[] _lut{set}{suffix} = __OntosLUT{suffix}.{set};");
        sb.Line(Inline);

        string methodName = $"Dispatch{set}{suffix.Replace("_", "")}";
        string lutField   = $"_lut{set}{suffix}";

        sb.OpenBlock($"public unsafe void {methodName}({opType} opcode)");
        EmitLUTInvocation(sb, index, lutField, delegateT);
        sb.CloseBlock();
    }

    internal static void EmitLUTInvocation(SourceBuilder sb, string index, string lutField, string delegateT)
    {
        sb.Line($"int lutIndex         = (int)({index});");
        sb.Line($"void* funcPtrAddress = (void*)global::System.Runtime.CompilerServices.Unsafe.Add(");
        sb.Line($"    ref global::System.Runtime.InteropServices.MemoryMarshal.GetArrayDataReference({lutField}),");
        sb.Line($"    lutIndex");
        sb.Line(");");
        sb.Line();
        sb.Line($"(({delegateT})funcPtrAddress)(this, opcode);");
    }

    private static void EmitWrappers(SourceBuilder sb, TargetModel model, string self, VFPOutput? vfp)
    {
        ARMVersion highest = model.Decoders[model.Decoders.Length - 1].Version;
        var sets           = highest >= ARMVersion.V4T ? [ InstructionSet.ARM, InstructionSet.Thumb ] : new[] { InstructionSet.ARM };

        sb.OpenBlock($"private static class {VersionSetup.OpsClass}");

        foreach (var set in sets)
        {
            string opType = set == InstructionSet.ARM ? "uint" : "ushort";

            sb.Line(Inline);
            sb.Line($"public static void {GroupInfo.PrefixOf(set)}_Undefined({self} t, {opType} opcode) => t.{GroupInfo.PrefixOf(set)}_Undefined(opcode);");
        }

        foreach (var set in sets)
        {
            foreach (var g in GroupCatalog.GroupsFor(set, highest))
            {
                EmitOpcodeWrapper(sb, g, self, set == InstructionSet.ARM ? "uint" : "ushort");
            }
        }

        if (vfp is not null)
            VFPEmitter.EmitWrappers(sb, self, vfp);
        sb.CloseBlock();
    }

    internal static void EmitWrapper(SourceBuilder sb, GroupInfo group, string self, string parameters, string arguments)
    {
        string generic    = group.Templated.Length > 0 ? "<T>" : "";
        string constraint = group.Templated.Length > 0 ? $" where T : struct, {group.TraitInterface}" : "";
        sb.Line(Inline);
        sb.Line($"public static void {group.WrapperName}{generic}({self} t, {parameters}){constraint} => t.{group.MethodName}{generic}({arguments});");
    }

    internal static void EmitOpcodeWrapper(SourceBuilder sb, GroupInfo group, string self, string opType)
    {
        string src = opType == "uint" ? "opcode" : "(uint)opcode";
        string args = string.Join(", ", group.Runtime.Select(p => OperandEmitter.FromOpcode(p, src)));
        if (group.NeedsOpcode)
            args = args.Length == 0 ? "opcode" : args + ", opcode";
        EmitWrapper(sb, group, self, $"{opType} opcode", args);
    }

    internal static void EmitLUT(SourceBuilder sb, string set, string self, string delegateT, string opType, LUT lut)
    {
        const string callSuffix = "(t, op)";
        string[] targets = new string[lut.Handlers.Length];

        for (int i = 0; i < lut.Handlers.Length; i++)
        {
            string body = lut.Handlers[i];

            if (body.StartsWith(VersionSetup.OpsClass + ".") && body.EndsWith(callSuffix))
            {
                targets[i] = $"(nint)({delegateT})&" + body.Substring(0, body.Length - callSuffix.Length);
                continue;
            }

            targets[i] = $"(nint)({delegateT})&{set}_{i}";
            sb.Line($"private static void {set}_{i}({self} t, {opType} op) {body}");
        }

        sb.Line();
        sb.OpenBlock($"private static nint[] Expand{set}(global::System.ReadOnlySpan<nint> handlers, global::System.ReadOnlySpan<ushort> map)");
        sb.Line($"nint[] lut = new nint[map.Length];");
        sb.Line("for (int i = 0; i < map.Length; i++) lut[i] = handlers[map[i]];");
        sb.Line("return lut;");
        sb.CloseBlock();

        sb.Line();
        sb.OpenBlock($"public static readonly nint[] {set} = Expand{set}", BlockType.ParameterList);

        sb.OpenBlock(null, BlockType.Collection);
        for (int i = 0; i < lut.Handlers.Length; i++)
            sb.Line(targets[i] + ",");

        sb.CloseBlock(",");

        sb.OpenBlock(null, BlockType.Collection);
        for (int i = 0; i < lut.Map.Length; i += 32)
        {
            StringBuilder row = new();

            for (int j = i; j < Math.Min(i + 32, lut.Map.Length); j++)
                row.Append(lut.Map[j]).Append(", ");

            sb.Line(row.ToString().TrimEnd());
        }
        sb.CloseBlock();

        sb.CloseBlock(";");
    }
}