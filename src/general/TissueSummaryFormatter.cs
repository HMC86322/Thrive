using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

/// <summary>
///   Builds the player-facing tissue summary shown by the multicellular editor. Kept separate from the Godot UI so
///   the text can be unit tested without a running scene.
/// </summary>
public static class TissueSummaryFormatter
{
    /// <summary>
    ///   Formats the composition as a short readable block. The supplied translate function must accept the
    ///   localization keys used here; tests can pass an identity function.
    /// </summary>
    public static string Format(TissueComposition composition, Func<string, string> translate)
    {
        var roleNames = new List<string>();

        foreach (var role in CellFunctionalRoleCalculator.AllRoles)
        {
            if ((composition.DividedRoles & role) != 0)
                roleNames.Add(translate($"CELL_FUNCTIONAL_ROLE_{role.ToString().ToUpperInvariant()}"));
        }

        var rolesText = roleNames.Count > 0 ?
            string.Join(", ", roleNames) :
            translate("CELL_LAYOUT_TISSUE_NO_DIVIDED_ROLES");

        var builder = new StringBuilder();
        builder.Append(string.Format(CultureInfo.InvariantCulture, translate("CELL_LAYOUT_TISSUE_SUMMARY"),
            composition.TissueBlockCount, composition.TissueCount, composition.CellTypeCount, rolesText));

        if (composition.TissueBlockCount > composition.CellTypeCount)
        {
            builder.Append('\n');
            builder.Append(string.Format(CultureInfo.InvariantCulture, translate("CELL_LAYOUT_TISSUE_FRAGMENTED"),
                composition.TissueBlockCount, composition.CellTypeCount));
        }

        return builder.ToString();
    }
}
