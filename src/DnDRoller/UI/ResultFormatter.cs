using DnDRoller.Models;

namespace DnDRoller.UI;

/// <summary>
///  Turns a <see cref="RollResult"/> into text, colored by damage type.
/// </summary>
public static class ResultFormatter
{
    /// <summary>
    ///  E.g. "Attack 22 (d20 15 + 7) — 9 Slashing (Total: 9)". Healing is shown but not added to the total.
    /// </summary>
    public static string ToText(RollResult result)
    {
        return string.Concat(ToSegments(result).Select(s => s.Text));
    }

    /// <summary>
    ///  Splits the result into segments colored by damage type.
    /// </summary>
    public static List<ResultSegment> ToSegments(RollResult result)
    {
        var damage = result.Damage;
        List<ResultSegment> segments = [];
        Color neutral = DamageColors.Default;
        if (result.IsNamedRoll)
        {
            return [NamedRoll(result)];
        }

        for (int i = 0; i < result.Attacks.Count; i++)
        {
            if (i > 0)
            {
                segments.Add(new(", ", neutral));
            }
            segments.Add(new(DescribeAttack(result.Attacks[i], result.CheckName), neutral));
        }

        if (result.Attacks.Count > 0 && damage.Count == 0)
        {
            return segments;
        }

        if (result.Attacks.Count > 0)
        {
            segments.Add(new(" — ", neutral));
        }

        bool first = true;
        foreach (var (type, value) in damage)
        {
            if (!first)
            {
                segments.Add(new(", ", neutral));
            }
            first = false;
            segments.Add(new($"{value} {type}", DamageColors.For(type)));
        }

        // Healing only: no damage total to show.
        if (result.HealingOnly)
        {
            return segments;
        }

        segments.Add(new(" ", neutral));
        segments.Add(new($"(Total: {result.TotalDamage})", neutral, Bold: true));
        return segments;
    }

    /// <summary>
    ///  One line per part of the result, for the text over the webcam image: attack rolls, each damage type
    ///  (healing included), then the total in bold, e.g. "18 Radiant", "13 Force", "(Total: 31)".
    ///  Same values, colors and total rules as <see cref="ToSegments"/>.
    /// </summary>
    public static List<ResultSegment> ToLines(RollResult result)
    {
        Color neutral = DamageColors.Default;
        if (result.IsNamedRoll)
        {
            return [NamedRoll(result)];
        }
        // Only the total of an attack roll or a check, e.g. "Arcana 13": the d20 and the bonus are in the app.
        List<ResultSegment> lines = [.. result.Attacks.Select(a =>
            new ResultSegment(DescribeAttack(a, result.CheckName, withDie: false), neutral))];
        // "Untyped" is not written over the webcam: the amount alone is shown (in its gray).
        lines.AddRange(result.Damage.Select(d => new ResultSegment(
            d.Key == "Untyped" ? $"{d.Value}" : $"{d.Value} {d.Key}", DamageColors.For(d.Key))));

        bool attacksOnly = result.Attacks.Count > 0 && result.Damage.Count == 0;
        if (!attacksOnly && !result.HealingOnly)
        {
            lines.Add(new($"(Total: {result.TotalDamage})", neutral, Bold: true));
        }
        return lines;
    }

    /// <summary>E.g. "d100 47" in bold (see <see cref="RollResult.IsNamedRoll"/>).</summary>
    private static ResultSegment NamedRoll(RollResult result) =>
        new($"{result.CheckName} {result.TotalDamage}", DamageColors.Default, Bold: true);

    /// <summary>
    ///  How the result was reached, one line per attack roll and per damage type, for the tooltip of a result:
    ///  <code>
    ///  Attack 22 = d20 [15, 8 discarded] + 7
    ///  Radiant 20 = 1d8 [6] ×2 (critical) + 12 − 1d4 [2]
    ///  Slashing 4 = 1d6 [2] + 2 (Rage)
    ///  </code>
    /// </summary>
    public static string ToDetailText(RollResult result)
    {
        return string.Join(Environment.NewLine, result.Details.Select(d =>
            DescribeDetail(d, result.CheckName, result.IsNamedRoll)));
    }

    private static string DescribeDetail(RollDetail detail, string? checkName, bool namedRoll)
    {
        bool d20Roll = detail.Label is "Attack" or "Check";
        string label = (detail.Label == "Check" || namedRoll) && checkName is not null ? checkName : detail.Label;
        var text = new System.Text.StringBuilder($"{label} {detail.Total} =");
        for (int i = 0; i < detail.Terms.Count; i++)
        {
            RollTerm term = detail.Terms[i];
            // Typographic minus: easier to see than "-" in a small tooltip.
            string sign = term.Sign < 0 ? "−" : "+";
            text.Append(i == 0 ? (term.Sign < 0 ? " −" : " ") : $" {sign} ");
            // The first term of an attack roll is its d20, written "d20" as in the result line.
            text.Append(DescribeTerm(term, attackDie: i == 0 && d20Roll));
        }

        if (detail.Terms.Count == 0)
        {
            text.Append(" 0");
        }
        if (d20Roll && detail.Terms.FirstOrDefault() is { Sides: 20, Values: [int die] })
        {
            text.Append(die switch
            {
                20 when detail.Label == "Check" => " (natural 20)",
                20 => " (natural 20: critical hit)",
                1 => " (natural 1)",
                _ => "",
            });
        }
        if (detail.RaisedToZero)
        {
            text.Append(" (below 0: counts as 0)");
        }
        return text.ToString();
    }

    /// <summary>E.g. "3d6 [4, 2, 5]", "1d8 [6] ×2 (critical)", "d20 [15, 8 discarded]", "1d4 [3] (Bless)", "7".</summary>
    private static string DescribeTerm(RollTerm term, bool attackDie)
    {
        string source = term.Source is null ? "" : $" ({term.Source})";
        if (!term.IsDice)
        {
            return $"{term.Values.Sum()}{source}";
        }

        string count = attackDie ? "" : term.Values.Count.ToString();
        IEnumerable<string> values = term.Values.Select(v => v.ToString())
            .Concat(term.Discarded.Select(v => $"{v} discarded"));
        string factor = term.Factor switch
        {
            1 => "",
            _ when term.Critical && term.Factor > 2 => $" ×{term.Factor} (critical, x2)",
            _ when term.Critical => $" ×{term.Factor} (critical)",
            _ => $" ×{term.Factor}",
        };
        return $"{count}d{term.Sides} [{string.Join(", ", values)}]{factor}{source}";
    }

    /// <summary>
    ///  E.g. "Attack 23 (d20 16 + 7)", "Attack 27 (d20 20 + 7) CRITICAL!"
    ///  or "Attack 23 (d20 16 + 7, advantage: 16 / 4)"; without <paramref name="withDie"/>: "Attack 23",
    ///  "Attack 27 CRITICAL!".
    /// </summary>
    /// <param name="checkName">Shown instead of "Check" for a check (see <see cref="RollResult.CheckName"/>).</param>
    private static string DescribeAttack(AttackRoll roll, string? checkName, bool withDie = true)
    {
        string bonus = roll.Bonus switch
        {
            > 0 => $" + {roll.Bonus}",
            < 0 => $" - {-roll.Bonus}",
            _ => "",
        };
        string note = roll.Die switch
        {
            20 when roll.IsCheck => " (natural 20)",
            20 => " CRITICAL!",
            1 => " (natural 1)",
            _ => "",
        };
        string mode = roll.OtherDie is int other
            ? roll.Mode == RollMode.Advantage
                ? $", advantage: {roll.Die} / {other}"
                : $", disadvantage: {roll.Die} / {other}"
            : "";
        string label = roll.IsCheck ? checkName ?? "Check" : "Attack";
        string die = withDie ? $" (d20 {roll.Die}{bonus}{mode})" : "";
        return $"{label} {roll.Total}{die}{note}";
    }
}
