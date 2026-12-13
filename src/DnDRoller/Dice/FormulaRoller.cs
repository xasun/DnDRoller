using System.Text.RegularExpressions;
using DnDRoller.Models;

namespace DnDRoller.Dice;

/// <summary>
///  Reads a damage formula (e.g. "7 Attack + 1d8 + 4 Slashing") and rolls the dice.
///  Has no UI dependency: usable from a test or another project.
/// </summary>
/// <remarks>
///  The dice source is given to the constructor: it receives the number of sides and returns a value
///  between 1 and that number. Defaults to <see cref="Random.Shared"/>; replace it for tests or physical dice.
/// </remarks>
public sealed partial class FormulaRoller
{
    /// <summary>Roller with random dice.</summary>
    public static FormulaRoller Default { get; } = new();

    /// <summary>
    ///  Dice source: receives the number of sides and the damage type the die belongs to
    ///  (null for an attack roll), and returns a value between 1 and the number of sides.
    /// </summary>
    private readonly Func<int, string?, int> rollDie;

    public FormulaRoller(Func<int, int>? rollDie = null)
    {
        Func<int, int> source = rollDie ?? RandomDie;
        this.rollDie = (sides, _) => source(sides);
    }

    private FormulaRoller(Func<int, string?, int> rollDie)
    {
        this.rollDie = rollDie;
    }

    private static int RandomDie(int sides) => Random.Shared.Next(1, sides + 1);

    /// <summary>
    ///  Lists the dice the formula will roll, in the exact order <see cref="ParseAndRoll"/> asks for them,
    ///  without rolling anything. Returns null if the formula is invalid.
    ///  Used to throw the dice in 3D first, then compute the result with <see cref="WithPresetDice"/>.
    /// </summary>
    public static List<PlannedDie>? PlanDice(string input)
    {
        List<PlannedDie> dice = [];
        var recorder = new FormulaRoller((sides, damageType) =>
        {
            dice.Add(new PlannedDie(sides, damageType));
            return 1;
        });
        return recorder.TryRoll(input, false, 1) is null ? null : dice;
    }

    /// <summary>
    ///  Roller that uses the given values in order (one per die of <see cref="PlanDice"/>), and random dice
    ///  for the missing ones (null, out of range or beyond the list). Single use: create one per roll.
    /// </summary>
    public static FormulaRoller WithPresetDice(IReadOnlyList<int?> values)
    {
        int index = 0;
        return new FormulaRoller(sides =>
        {
            int? value = index < values.Count ? values[index] : null;
            index++;
            return value is int v && v >= 1 && v <= sides ? v : RandomDie(sides);
        });
    }

    [GeneratedRegex(@"^\d+d\d+$")]
    private static partial Regex DiceFormat();

    [GeneratedRegex(@"(-?\d+d\d+|-?\d+|\w+)")]
    private static partial Regex FormulaParts();

    /// <summary>
    ///  Words that roll a d20 to hit instead of naming a damage type.
    ///  "Attaque" (French) is still accepted for existing formulas.
    /// </summary>
    private static readonly HashSet<string> AttackWords = new(StringComparer.OrdinalIgnoreCase) { "Attack", "Attaque" };

    /// <summary>
    ///  Adds bonus formulas (one after the other) to a formula, without rolling anything.
    /// </summary>
    public static string Combine(string formula, IEnumerable<string> bonuses)
    {
        return bonuses.Aggregate(formula, AddBonus);
    }

    /// <summary>
    ///  Adds a bonus formula to a formula, so that each part lands where it belongs:
    ///  <list type="bullet">
    ///   <item>the amounts before an attack word ("1d4 Attack", Bless) go into every attack roll of the formula,
    ///    e.g. "19 Attack + 1d8 Slashing" → "19 + 1d4 Attack + 1d8 Slashing" (a new attack roll if there is none);</item>
    ///   <item>the damage goes after the formula's damage, but before an amount left without a type at its end,
    ///    which would otherwise take the bonus's type.</item>
    ///  </list>
    /// </summary>
    public static string AddBonus(string formula, string bonus)
    {
        // Split the bonus: amounts for the attack rolls, and damage segments ("1d6 Fire").
        List<string> attackParts = [];
        List<string> damage = [];
        List<string> current = [];
        foreach (Match match in FormulaParts().Matches(bonus).Cast<Match>())
        {
            string part = match.Groups[1].Value;
            if (IsInDiceFormat(part) || int.TryParse(part, out _))
            {
                current.Add(part);
                continue;
            }

            if (AttackWords.Contains(part))
            {
                attackParts.AddRange(current);
            }
            else
            {
                damage.Add(string.Join(" ", [string.Join(" + ", current), part]).Trim());
            }
            current = [];
        }
        if (current.Count > 0)
        {
            damage.Add(string.Join(" + ", current));
        }

        List<Match> formulaParts = [.. FormulaParts().Matches(formula).Cast<Match>()];
        List<Match> attackWords = [.. formulaParts.Where(m => AttackWords.Contains(m.Groups[1].Value))];
        if (attackParts.Count > 0 && attackWords.Count == 0)
        {
            // No attack roll in the formula: the bonus brings its own, before its damage.
            damage.Insert(0, $"{string.Join(" + ", attackParts)} Attack");
        }

        // Insertions (position, text), applied from the end so the positions stay valid.
        List<(int Index, string Text)> insertions = [];
        if (attackParts.Count > 0)
        {
            insertions.AddRange(attackWords.Select(w => (w.Index, $"+ {string.Join(" + ", attackParts)} ")));
        }

        if (damage.Count > 0)
        {
            string damageText = string.Join(" + ", damage);
            int lastWord = formulaParts.FindLastIndex(m => !IsInDiceFormat(m.Value) && !int.TryParse(m.Value, out _));
            if (formula.Trim().Length == 0)
            {
                return damageText;
            }
            else if (lastWord < formulaParts.Count - 1)
            {
                // Amount without a type at the end: insert the damage before it.
                insertions.Add((formulaParts[lastWord + 1].Index, damageText + " + "));
            }
            else
            {
                insertions.Add((formula.TrimEnd().Length, " + " + damageText));
            }
        }

        string result = formula;
        foreach (var (index, text) in insertions.OrderByDescending(i => i.Index))
        {
            result = result.Insert(index, text);
        }
        return result;
    }

    /// <summary>
    ///  Like <see cref="ParseAndRoll"/>, but returns null instead of throwing when the formula is invalid.
    /// </summary>
    public RollResult? TryRoll(string input, bool critical, int multiplier)
    {
        try
        {
            return ParseAndRoll(input, critical, multiplier);
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <param name="critical">"Critical hit" box checked. A natural 20 on an attack roll also turns it on.</param>
    /// <param name="multiplier">Additional multiplier for damage dice ("x2" box).</param>
    public RollResult ParseAndRoll(string input, bool critical, int multiplier)
    {
        // Split the formula into segments: amounts followed (or not, for the last one) by a word.
        List<(List<string> Parts, string? Word)> segments = [];
        List<string> current = [];
        foreach (Match match in FormulaParts().Matches(input).Cast<Match>())
        {
            string part = match.Groups[1].Value.Trim();
            if (IsInDiceFormat(part) || int.TryParse(part, out _))
            {
                current.Add(part);
            }
            else
            {
                segments.Add((current, part));
                current = [];
            }
        }
        segments.Add((current, null));

        RollResult result = new();

        // Attack rolls first: a natural 20 makes the damage critical, wherever it is in the formula.
        foreach (var (parts, word) in segments)
        {
            if (word != null && AttackWords.Contains(word))
            {
                var roll = new AttackRoll(rollDie(20, null), Sum(parts, 1, null));
                result.Attacks.Add(roll);
                critical |= roll.Die == 20;
            }
        }

        result.Critical = critical;
        int diceFactor = (critical ? 2 : 1) * multiplier;
        var damage = result.Damage;

        foreach (var (parts, word) in segments)
        {
            if (word != null && AttackWords.Contains(word))
            {
                continue;
            }

            // Healing is never doubled by a critical hit (the "x2" multiplier still applies).
            int fixedValue = Sum(parts, word != null && RollResult.IsHeal(word) ? multiplier : diceFactor, word ?? "Untyped");
            // Amount left without a type at the end
            if (word == null)
            {
                if (fixedValue > 0)
                {
                    damage["Untyped"] = fixedValue;
                }
            }
            // Word naming a damage type
            else if (damage.ContainsKey(word))
            {
                damage[word] += fixedValue;
            }
            else
            {
                damage[word] = fixedValue;
            }
        }

        return result;
    }

    /// <summary>
    ///  Rolls the dice and adds the fixed numbers of a segment. The factor only applies to dice.
    /// </summary>
    /// <param name="damageType">Type the segment's dice belong to, null for an attack roll.</param>
    private int Sum(List<string> parts, int diceFactor, string? damageType)
    {
        int fixedValue = 0;
        foreach (string part in parts)
        {
            // Dice to roll
            if (IsInDiceFormat(part))
            {
                int indexD = part.IndexOf('d');
                int numDice = int.Parse(part[..indexD]);
                int numSides = int.Parse(part[(indexD + 1)..]);

                fixedValue += RollDice(numDice, numSides, diceFactor, damageType);
            }
            // Otherwise a fixed number
            else
            {
                fixedValue += int.Parse(part);
            }
        }
        return fixedValue;
    }

    private static bool IsInDiceFormat(string input)
    {
        return DiceFormat().IsMatch(input);
    }

    private int RollDice(int numDice, int numSides, int diceFactor, string? damageType)
    {
        int result = 0;
        for (int i = 0; i < numDice; i++)
        {
            result += rollDie(numSides, damageType);
        }

        return result * diceFactor;
    }
}
