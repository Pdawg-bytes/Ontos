using System;
using System.Linq;
using System.Text;
using Ontos.Core.ARM32;
using Ontos.ARM32.Databases;
using System.Collections.Generic;
using Ontos.Generators.Core.Collections;

namespace Ontos.ARM32.Setup;

internal sealed record VersionOutput(ARMVersion Version, LUT ARM, LUT? ARMUnconditional, LUT? Thumb, EquatableArray<Trait> Traits);

internal static class VersionSetup
{
    internal const string OpsClass = "__OntosWrappers";

    private const uint CondNibble = 0xF0000000;

    internal static readonly KeyLayout ARMKey           = new([new BitRange(20, 27), new BitRange(4, 7)]);
    internal static readonly KeyLayout UnconditionalKey = new([new BitRange(20, 27), new BitRange(16, 16), new BitRange(4, 4)]);
    internal static readonly KeyLayout ThumbKey         = new([new BitRange(6, 15)]);

    internal static VersionOutput Build(ARMVersion version)
    {
        HashSet<Trait> traits = [];

        LUT arm      = BuildLUT(InstructionSet.ARM, version, traits);
        LUT? uncond  = version >= ARMVersion.V5  ? BuildLUT(InstructionSet.ARM, version, traits, true) : null;
        LUT? thumb   = version >= ARMVersion.V4T ? BuildLUT(InstructionSet.Thumb, version, traits) : null;

        return new VersionOutput(version, arm, uncond, thumb, DecodeTable.SortTraits(traits));
    }

    private static bool IsUnconditional(InstructionPair i, ARMVersion version)
    {
        if ((i.Definition.Expected & CondNibble) == CondNibble)
            return true;

        OverrideRule? rule = GroupCatalog.RuleFor(i.Group.Override);
        return rule is { Parameter: null } && version >= rule.Since;
    }

    private static LUT BuildLUT(InstructionSet set, ARMVersion version, HashSet<Trait> traits, bool uncond = false)
    {
        bool arm = set == InstructionSet.ARM;
        KeyLayout layout = uncond ? UnconditionalKey : arm ? ARMKey : ThumbKey;

        InstructionPair[] instructions = [..DecodeTable.Instructions(GroupCatalog.GroupsFor(set, version)).Where(i => uncond
            ? IsUnconditional(i, version)
            : !arm || (i.Definition.Expected & CondNibble) != CondNibble)];

        uint fixedBits = uncond ? CondNibble : 0;
        return DecodeTable.Build(layout, instructions, fixedBits, (op, matches) =>
            matches.Length == 0 ? Call(set, null, null) :
            ResolveMatches(set, matches, op, layout.Mask | fixedBits, version, traits));
    }

    private static string ResolveMatches(InstructionSet set, InstructionPair[] matches, uint op, uint lutMask, ARMVersion version, HashSet<Trait> traits)
    {
        List<(string Call, List<(uint Mask, uint Expected)>? Conditions)> cases = [];

        foreach (var pair in matches)
        {
            uint runtimeBits = DecodeTable.Mask(pair.Group.Runtime.SelectMany(p => p.Ranges));
            uint residual    = pair.Definition.Mask & ~lutMask & ~runtimeBits;
            string call      = Resolve(set, pair.Group, op, version, traits);
            var condition    = (residual, pair.Definition.Expected & residual);

            int existing = cases.FindIndex(c => c.Call == call);

            if (existing < 0)
                cases.Add((call, residual == 0 ? null : [condition]));
            else if (cases[existing].Conditions is not null)
            {
                if (residual == 0)
                    cases[existing] = (call, null);
                else if (!cases[existing].Conditions!.Contains(condition))
                    cases[existing].Conditions!.Add(condition);
            }

            int unconditional = cases.FindIndex(c => c.Conditions is null);

            if (unconditional >= 0)
            {
                cases.RemoveRange(unconditional + 1, cases.Count - unconditional - 1);
                break;
            }
        }

        cases[cases.Count - 1] = (cases[cases.Count - 1].Call, null);

        if (cases.Count == 1)
            return cases[0].Call;

        StringBuilder sb = new("{ ");

        foreach (var (call, conditions) in cases)
        {
            if (conditions is null)
            {
                sb.Append(call).Append("; }");
                return sb.ToString();
            }

            sb.Append("if (").Append(Test(conditions)).Append(") ").Append(call).Append("; else ");
        }

        sb.Append(Call(set, null, null)).Append("; }");
        return sb.ToString();
    }


    private static string Test(List<(uint Mask, uint Expected)> conditions)
    {
        static string One((uint Mask, uint Expected) p) => $"(op & 0x{p.Mask:X}) == 0x{p.Expected:X}";
        return conditions.Count == 1 ? One(conditions[0]) : string.Join(" || ", conditions.Select(p => "(" + One(p) + ")"));
    }

    private static string Resolve(InstructionSet set, GroupInfo g, uint op, ARMVersion version, HashSet<Trait> traits, string self = "t")
    {
        uint[] values      = DecodeTable.TraitValues(g, op);
        OverrideRule? rule = GroupCatalog.RuleFor(g.Override);

        if (rule is { Parameter: not null } && version < rule.Since)
        {
            int i = Array.FindIndex(g.Templated, p => p.Name == rule.Parameter);

            if (rule.NonZero ? values[i] != 0 : values[i] == 1)
                return Call(set, null, null, self);
        }

        Trait? trait = DecodeTable.AddTrait(g, values, traits);
        return Call(set, g, trait, self);
    }

    private static string Call(InstructionSet set, GroupInfo? g, Trait? trait, string self = "t")
    {
        string method = g?.WrapperName ?? $"{GroupInfo.PrefixOf(set)}_Undefined";
        return DecodeTable.Call(OpsClass, method, trait, $"{self}, op");
    }
}