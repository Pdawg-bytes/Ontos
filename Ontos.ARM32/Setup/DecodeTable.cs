using System;
using System.Linq;
using Ontos.ARM32.Databases;
using System.Collections.Generic;
using Ontos.Generators.Core.Collections;

namespace Ontos.ARM32.Setup;

internal sealed record Trait(InstructionSet Set, string Group, EquatableArray<uint> Values)
{
    internal GroupInfo Info => GroupCatalog.Find(Set, Group);
    internal string Name    => $"{Info.MethodName}_{string.Join("_", Values)}";
}

internal sealed record LUT(EquatableArray<string> Handlers, EquatableArray<ushort> Map);
internal readonly record struct InstructionPair(Instruction Definition, GroupInfo Group);

internal sealed class KeyLayout
{
    internal BitRange[] Ranges { get; }
    internal uint Mask         { get; }
    internal int Size          { get; }

    internal KeyLayout(BitRange[] ranges)
    {
        Ranges    = ranges;
        int width = 0;
        uint mask = 0;

        foreach (var range in ranges)
        {
            if (range.Lo > range.Hi || range.Hi >= 32)
                throw new InvalidOperationException("Invalid decoder key range.");

            uint part = (uint)(((1UL << (range.Hi - range.Lo + 1)) - 1) << range.Lo);
            if ((mask & part) != 0)
                throw new InvalidOperationException("Overlapping decoder key ranges.");

            mask  |= part;
            width += range.Hi - range.Lo + 1;
        }

        if (width == 0 || width > 16)
            throw new InvalidOperationException("Decoder key width must be between 1 and 16 bits.");

        Mask = mask;
        Size = 1 << width;
    }

    internal uint Pack(uint opcode) => DecodeTable.Extract(opcode, Ranges);

    internal uint Expand(uint key)
    {
        uint opcode = 0;

        for (int i = Ranges.Length - 1; i >= 0; i--)
        {
            BitRange range = Ranges[i];
            int width      = range.Hi - range.Lo + 1;
            opcode        |= (key & (uint)((1UL << width) - 1)) << range.Lo;
            key          >>= width;
        }

        return opcode;
    }
}

internal static class DecodeTable
{
    internal static int PopCount(uint value)
    {
        int count = 0;
        for (; value != 0; value &= value - 1) count++;
        return count;
    }

    internal static uint Mask(IEnumerable<BitRange> ranges)
    {
        uint mask = 0;

        foreach (var range in ranges)
            mask |= (uint)(((1UL << (range.Hi - range.Lo + 1)) - 1) << range.Lo);

        return mask;
    }

    internal static uint Extract(uint opcode, IEnumerable<BitRange> ranges)
    {
        uint result = 0;

        foreach (var range in ranges)
        {
            int width = range.Hi - range.Lo + 1;
            result    = (uint)(((ulong)result << width) | ((opcode >> range.Lo) & ((1UL << width) - 1)));
        }

        return result;
    }

    internal static uint[] TraitValues(GroupInfo group, uint opcode) => [..group.Templated.Select(p => Extract(opcode, p.Ranges))];

    internal static Trait? AddTrait(GroupInfo group, uint[] values, HashSet<Trait> traits)
    {
        if (values.Length == 0)
            return null;

        Trait trait = new(group.Set, group.Name, values.ToEquatableArray());
        traits.Add(trait);
        return trait;
    }

    internal static string Call(string wrappers, string method, Trait? trait, string arguments)
    {
        string generic = trait is null ? "" : $"<{trait.Name}>";
        return $"{wrappers}.{method}{generic}({arguments})";
    }

    internal static EquatableArray<Trait> SortTraits(HashSet<Trait> traits) =>
        traits.OrderBy(t => t.Name, StringComparer.Ordinal).ToEquatableArray();

    internal static InstructionPair[] Instructions(IEnumerable<GroupInfo> groups) =>
        [..groups.SelectMany(g => g.Instructions.Select(i => new InstructionPair(i, g)))
            .OrderByDescending(i => PopCount(i.Definition.Mask))
            .ThenByDescending(i => PopCount(i.Definition.Expected))];


    internal static LUT Build(KeyLayout layout, IEnumerable<InstructionPair> instructions, uint fixedBits,
        Func<uint, InstructionPair[], string> resolve)
    {
        var keyed = instructions.Select(i => (Pair: i, Mask: layout.Pack(i.Definition.Mask), Expected: layout.Pack(i.Definition.Expected))).ToArray();

        Dictionary<string, ushort> ids = new(StringComparer.Ordinal);
        List<string> handlers          = [];
        ushort[] map                   = new ushort[layout.Size];

        for (int key = 0; key < map.Length; key++)
        {
            InstructionPair[] matches = [..keyed.Where(k => ((uint)key & k.Mask) == k.Expected).Select(k => k.Pair)];
            string handler            = resolve(layout.Expand((uint)key) | fixedBits, matches);

            if (!ids.TryGetValue(handler, out ushort id))
            {
                id = checked((ushort)handlers.Count);
                ids.Add(handler, id);
                handlers.Add(handler);
            }

            map[key] = id;
        }

        return new LUT(handlers.ToEquatableArray(), map.ToEquatableArray());
    }
}