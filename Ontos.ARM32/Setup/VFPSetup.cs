using System;
using System.Linq;
using Ontos.ARM32.Databases;
using System.Collections.Generic;
using Ontos.Generators.Core.Collections;

namespace Ontos.ARM32.Setup;

internal sealed record VFPRootOutput(VFPDecoderDefinition Definition, LUT Table);
internal sealed record VFPOutput(VFPRootOutput[] Roots, EquatableArray<Trait> Traits);

internal static class VFPSetup
{
    internal static VFPOutput Build()
    {
        HashSet<Trait> traits     = [];
        List<VFPRootOutput> roots = [];

        foreach (var root in InstructionDatabase.VFPDatabase)
        {
            GroupInfo armGroup = GroupCatalog.Find(InstructionSet.ARM, root.Root.ToString());
            GroupInfo[] groups = [..root.Groups.Select(g => GroupCatalog.Find(InstructionSet.VFP, g.Group.ToString()))];
            KeyLayout layout   = new(root.KeyBits);
            uint available     = DecodeTable.Mask(armGroup.Parameters.SelectMany(p => p.Ranges));

            if ((layout.Mask & ~available) != 0)
                throw new InvalidOperationException($"VFP key for {root.Root} uses unavailable ARM bits.");

            foreach (var group in groups)
            {
                if ((DecodeTable.Mask(group.Templated.SelectMany(p => p.Ranges)) & ~layout.Mask) != 0 ||
                    (DecodeTable.Mask(group.Runtime.SelectMany(p => p.Ranges)) & ~available) != 0 ||
                    group.Instructions.Any(i => (i.Mask & ~layout.Mask) != 0 || (i.Expected & ~i.Mask) != 0))
                    throw new InvalidOperationException($"Invalid VFP definition for {group.Name}.");
            }

            string undefined = DecodeTable.Call(VersionSetup.OpsClass, $"VFP_{root.Root}_Undefined", null, "t, op");
            LUT table        = DecodeTable.Build(layout, DecodeTable.Instructions(groups), 0, (opcode, matches) =>
            {
                if (matches.Length == 0)
                    return undefined;

                var match       = matches[0];
                int specificity = DecodeTable.PopCount(match.Definition.Mask);

                if (matches.Any(x => DecodeTable.PopCount(x.Definition.Mask) == specificity && x.Group != match.Group))
                    throw new InvalidOperationException($"Ambiguous VFP key in {root.Root}: {layout.Pack(opcode)}.");

                Trait? trait = DecodeTable.AddTrait(match.Group, DecodeTable.TraitValues(match.Group, opcode), traits);
                return DecodeTable.Call(VersionSetup.OpsClass, match.Group.WrapperName, trait, "t, op");
            });

            roots.Add(new VFPRootOutput(root, table));
        }

        return new VFPOutput([..roots], DecodeTable.SortTraits(traits));
    }
}