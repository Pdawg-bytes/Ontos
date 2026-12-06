using System.Linq;
using Ontos.ARM32.Setup;
using Ontos.ARM32.Databases;
using System.Collections.Generic;

namespace Ontos.ARM32.Emission;

internal static class OperandEmitter
{
    private readonly record struct Term(string Source, int InputLo, int Width, int OutputLo);


    internal static string FromOpcode(ParameterInfo parameter, string opcode) =>
        FromOpcode(parameter.Ranges, opcode, parameter.RuntimeTypeName == "bool");

    internal static string FromOpcode(IEnumerable<BitRange> ranges, string opcode, bool boolean = false)
    {
        int output       = ranges.Sum(r => r.Hi - r.Lo + 1);
        List<Term> terms = [];

        foreach (var range in ranges)
        {
            int width  = range.Hi - range.Lo + 1;
            output    -= width;

            terms.Add(new Term(opcode, range.Lo, width, output));
        }

        return Build(terms, boolean);
    }

    private static string Build(IEnumerable<Term> parts, bool boolean)
    {
        List<string> terms = [];

        foreach (var part in parts)
        {
            int diff   = part.InputLo - part.OutputLo;
            string src = diff > 0 ? $"({part.Source} >> {diff})" : diff < 0 ? $"({part.Source} << {-diff})" : part.Source;

            if (part.InputLo + part.Width == 32 && part.OutputLo == 0)
            {
                terms.Add(diff > 0 ? $"{part.Source} >> {diff}" : part.Source);
                continue;
            }

            ulong mask       = ((1UL << part.Width) - 1) << part.OutputLo;
            string formatted = mask <= 0xFF ? $"0x{mask:X2}" : mask <= 0xFFFF ? $"0x{mask:X4}" : $"0x{mask:X}";

            terms.Add(diff == 0 ? $"{part.Source} & {formatted}" : $"{src} & {formatted}");
        }

        string value = terms.Count == 1 ? terms[0] : string.Join(" | ", terms.Select(t => $"({t})"));
        return boolean ? $"({value}) != 0" : value;
    }
}