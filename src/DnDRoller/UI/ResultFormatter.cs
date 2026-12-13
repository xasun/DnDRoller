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

        for (int i = 0; i < result.Attacks.Count; i++)
        {
            if (i > 0)
            {
                segments.Add(new(", ", neutral));
            }
            segments.Add(new(DescribeAttack(result.Attacks[i]), neutral));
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
        List<ResultSegment> lines = [.. result.Attacks.Select(a => new ResultSegment(DescribeAttack(a), neutral))];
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

    /// <summary>
    ///  E.g. "Attack 23 (d20 16 + 7)", "Attack 27 (d20 20 + 7) CRITICAL!"
    ///  or "Attack 23 (d20 16 + 7, advantage: 16 / 4)".
    /// </summary>
    private static string DescribeAttack(AttackRoll roll)
    {
        string bonus = roll.Bonus switch
        {
            > 0 => $" + {roll.Bonus}",
            < 0 => $" - {-roll.Bonus}",
            _ => "",
        };
        string note = roll.Die switch
        {
            20 => " CRITICAL!",
            1 => " (natural 1)",
            _ => "",
        };
        string mode = roll.OtherDie is int other
            ? roll.Mode == RollMode.Advantage
                ? $", advantage: {roll.Die} / {other}"
                : $", disadvantage: {roll.Die} / {other}"
            : "";
        return $"Attack {roll.Total} (d20 {roll.Die}{bonus}{mode}){note}";
    }
}
