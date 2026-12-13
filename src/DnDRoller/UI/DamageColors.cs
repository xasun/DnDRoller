namespace DnDRoller.UI;

/// <summary>
///  Display color of each D&amp;D 5e damage type (English and French names).
///  Lookup ignores case: "fire", "Fire" and "FIRE" give the same color.
/// </summary>
public static class DamageColors
{
    /// <summary>Color of an unknown type (e.g. "Holy").</summary>
    public static readonly Color Default = Color.Black;

    private static readonly Dictionary<string, Color> colors = Create();

    private static Dictionary<string, Color> Create()
    {
        var table = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);

        // Each line: color, English name, then French names (with and without accents).
        // The indexer avoids an error when a name is the same in both languages (Force, Radiant, Poison).
        void Add(string hex, params string[] names)
        {
            Color color = ColorTranslator.FromHtml(hex);
            foreach (string name in names)
            {
                table[name] = color;
            }
        }

        Add("#7CB518", "Acid", "Acide");
        Add("#8B5A2B", "Bludgeoning", "Contondant");
        Add("#0288D1", "Cold", "Froid");
        Add("#E65100", "Fire", "Feu");
        Add("#5C6BC0", "Force");
        Add("#C77C00", "Lightning", "Foudre");
        Add("#2E4A2E", "Necrotic", "Nécrotique", "Necrotique");
        Add("#607D8B", "Piercing", "Perforant");
        Add("#2E7D32", "Poison");
        Add("#D81B60", "Psychic", "Psychique");
        Add("#C9A227", "Radiant");
        Add("#B71C1C", "Slashing", "Tranchant");
        Add("#283593", "Thunder", "Tonnerre");
        Add("#757575", "Untyped");
        Add("#00A86B", "Heal", "Healing", "Soin");

        return table;
    }

    /// <summary>
    ///  Color of the damage type, or <see cref="Default"/> if the type is unknown.
    /// </summary>
    public static Color For(string? damageType)
    {
        return damageType is not null && colors.TryGetValue(damageType.Trim(), out Color color)
            ? color
            : Default;
    }
}
