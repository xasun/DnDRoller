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
    /// <param name="mode">With advantage or disadvantage, each attack roll plans two d20.</param>
    public static List<PlannedDie>? PlanDice(string input, RollMode mode = RollMode.Normal)
    {
        List<PlannedDie> dice = [];
        var recorder = new FormulaRoller((sides, damageType) =>
        {
            dice.Add(new PlannedDie(sides, damageType));
            return 1;
        });
        return recorder.TryRoll(input, false, 1, mode) is null ? null : dice;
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

    [GeneratedRegex(@"^-?\d+d\d+$")]
    private static partial Regex DiceFormat();

    /// <summary>
    ///  Dice, numbers and words. A minus sign before dice or a number makes it negative,
    ///  even with spaces in between ("1d8 - 1d6", "1d8 -2"); use <see cref="PartText"/> to read a match.
    /// </summary>
    [GeneratedRegex(@"((?:-\s*)?\d+d\d+|(?:-\s*)?\d+|\w+)")]
    private static partial Regex FormulaParts();

    /// <summary>Text of a formula part without the spaces after a minus sign ("- 1d6" → "-1d6").</summary>
    private static string PartText(Match match) => string.Concat(match.Groups[1].Value.Where(c => !char.IsWhiteSpace(c)));

    /// <summary>
    ///  Words that roll a d20 to hit instead of naming a damage type.
    ///  "Attaque" (French) is still accepted for existing formulas.
    /// </summary>
    private static readonly HashSet<string> AttackWords = new(StringComparer.OrdinalIgnoreCase) { "Attack", "Attaque" };

    /// <summary>
    ///  Words that roll a d20 for an ability check or a saving throw: like an attack roll (advantage, disadvantage),
    ///  but a natural 20 is not a critical hit.
    /// </summary>
    private static readonly HashSet<string> CheckWords = new(StringComparer.OrdinalIgnoreCase) { "Check" };

    private static bool IsD20Word(string word) => AttackWords.Contains(word) || CheckWords.Contains(word);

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
    ///    which would otherwise take the bonus's type;</item>
    ///   <item>the amounts before a check word ("1d4 Check", Guidance) go into every check roll of the formula
    ///    (none is added if there is none). A formula made only of checks ("5 Check", a skill) only gets those:
    ///    neither the damage nor the attack roll of the bonus.</item>
    ///  </list>
    /// </summary>
    public static string AddBonus(string formula, string bonus) => AddBonus(formula, bonus, out _);

    /// <summary>
    ///  Like <see cref="Combine(string, IEnumerable{string})"/>, and lists in <paramref name="sources"/> the parts of the
    ///  result that come from each bonus, so the roll's detail can name them (<see cref="ParseAndRoll"/>).
    /// </summary>
    /// <param name="bonuses">Name and formula of each bonus.</param>
    /// <param name="sources">Filled with the bonus parts; ranges already in it are moved as text is inserted.</param>
    public static string Combine(string formula, IEnumerable<(string Name, string Formula)> bonuses, List<FormulaSource> sources)
    {
        foreach (var (name, bonus) in bonuses)
        {
            formula = AddBonus(formula, bonus, out var inserted);
            // From the end, as AddBonus applies them: each insertion moves what is after it.
            foreach (var (index, length) in inserted.OrderByDescending(i => i.Index))
            {
                for (int k = 0; k < sources.Count; k++)
                {
                    FormulaSource source = sources[k];
                    if (source.Start >= index)
                    {
                        sources[k] = source with { Start = source.Start + length };
                    }
                    else if (source.Start + source.Length > index)
                    {
                        // Inserted inside an earlier bonus (its own attack roll): that range grows,
                        // and the new one, added after it, wins when looking up a position.
                        sources[k] = source with { Length = source.Length + length };
                    }
                }
                sources.Add(new FormulaSource(index, length, name));
            }
        }
        return formula;
    }

    /// <param name="inserted">Text added, as (index in <paramref name="formula"/>, length).</param>
    private static string AddBonus(string formula, string bonus, out List<(int Index, int Length)> inserted)
    {
        inserted = [];
        // Split the bonus: amounts for the attack rolls and the checks, and damage segments ("1d6 Fire").
        List<string> attackParts = [];
        List<string> checkParts = [];
        List<string> damage = [];
        List<string> current = [];
        foreach (Match match in FormulaParts().Matches(bonus).Cast<Match>())
        {
            string part = PartText(match);
            if (IsInDiceFormat(part) || int.TryParse(part, out _))
            {
                current.Add(part);
                continue;
            }

            if (AttackWords.Contains(part))
            {
                attackParts.AddRange(current);
            }
            else if (CheckWords.Contains(part))
            {
                checkParts.AddRange(current);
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
        List<Match> checkWords = [.. formulaParts.Where(m => CheckWords.Contains(m.Groups[1].Value))];
        bool checksOnly = checkWords.Count > 0
            && formulaParts.All(m => CheckWords.Contains(m.Groups[1].Value) || IsInDiceFormat(PartText(m)) || int.TryParse(PartText(m), out _))
            && CheckWords.Contains(formulaParts[^1].Groups[1].Value);
        if (checksOnly)
        {
            attackParts.Clear();
            damage.Clear();
        }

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
        if (checkParts.Count > 0)
        {
            insertions.AddRange(checkWords.Select(w => (w.Index, $"+ {string.Join(" + ", checkParts)} ")));
        }

        if (damage.Count > 0)
        {
            string damageText = string.Join(" + ", damage);
            int lastWord = formulaParts.FindLastIndex(m => !IsInDiceFormat(PartText(m)) && !int.TryParse(PartText(m), out _));
            if (formula.Trim().Length == 0)
            {
                inserted.Add((0, damageText.Length));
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
            inserted.Add((index, text.Length));
        }
        return result;
    }

    /// <summary>
    ///  Like <see cref="ParseAndRoll"/>, but returns null instead of throwing when the formula is invalid.
    /// </summary>
    public RollResult? TryRoll(string input, bool critical, int multiplier, RollMode mode = RollMode.Normal,
        IReadOnlyList<FormulaSource>? sources = null)
    {
        try
        {
            return ParseAndRoll(input, critical, multiplier, mode, sources);
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>A die or number of a formula, and the bonus it comes from (null for the formula itself).</summary>
    private readonly record struct Part(string Text, string? Source);

    /// <param name="critical">"Critical hit" box checked. A natural 20 on an attack roll also turns it on.</param>
    /// <param name="multiplier">Additional multiplier for damage dice ("x2" box).</param>
    /// <param name="mode">Advantage / disadvantage: each attack roll rolls two d20 and keeps the highest / lowest.</param>
    /// <param name="sources">Parts of the formula that come from bonuses (see <see cref="Combine(string, IEnumerable{ValueTuple{string, string}}, List{FormulaSource})"/>), to name them in <see cref="RollResult.Details"/>.</param>
    public RollResult ParseAndRoll(string input, bool critical, int multiplier, RollMode mode = RollMode.Normal,
        IReadOnlyList<FormulaSource>? sources = null)
    {
        // The last range containing the position wins: a bonus inserted inside an earlier one.
        string? SourceAt(int index) => sources?.LastOrDefault(s => s.Contains(index))?.Name;

        // Split the formula into segments: amounts followed (or not, for the last one) by a word.
        List<(List<Part> Parts, string? Word)> segments = [];
        List<Part> current = [];
        foreach (Match match in FormulaParts().Matches(input).Cast<Match>())
        {
            string part = PartText(match);
            if (IsInDiceFormat(part) || int.TryParse(part, out _))
            {
                current.Add(new Part(part, SourceAt(match.Index)));
            }
            else
            {
                segments.Add((current, part));
                current = [];
            }
        }
        segments.Add((current, null));

        RollResult result = new();
        List<RollDetail> attackDetails = [];

        // Attack rolls (and checks) first: a natural 20 on an attack makes the damage critical, wherever it is in the formula.
        foreach (var (parts, word) in segments)
        {
            if (word != null && IsD20Word(word))
            {
                bool isCheck = CheckWords.Contains(word);
                List<RollTerm> terms = [];
                var roll = RollAttack(mode, () => Sum(parts, 1, false, null, terms), terms) with { IsCheck = isCheck };
                result.Attacks.Add(roll);
                attackDetails.Add(new RollDetail(isCheck ? "Check" : "Attack", roll.Total, terms));
                critical |= roll.Die == 20 && !isCheck;
            }
        }

        result.Critical = critical;
        int diceFactor = (critical ? 2 : 1) * multiplier;
        var damage = result.Damage;
        Dictionary<string, List<RollTerm>> damageTerms = [];

        foreach (var (parts, word) in segments)
        {
            if (word != null && IsD20Word(word))
            {
                continue;
            }

            // Healing is never doubled by a critical hit (the "x2" multiplier still applies).
            bool heal = word != null && RollResult.IsHeal(word);
            string type = word ?? "Untyped";
            if (!damageTerms.TryGetValue(type, out List<RollTerm>? terms))
            {
                terms = damageTerms[type] = [];
            }
            int fixedValue = Sum(parts, heal ? multiplier : diceFactor, critical && !heal, type, terms);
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

        // Negative dice or numbers can't bring a damage type (or healing) below 0.
        foreach (string type in damage.Keys.ToList())
        {
            damage[type] = Math.Max(0, damage[type]);
        }

        result.Details.AddRange(attackDetails);
        result.Details.AddRange(damage.Select(d => new RollDetail(d.Key, d.Value, damageTerms[d.Key])));
        return result;
    }

    /// <summary>
    ///  Rolls the d20 of an attack roll: one die, or two with advantage / disadvantage (highest / lowest kept).
    ///  The d20 are rolled before the bonus dice (same order as <see cref="PlanDice"/>).
    /// </summary>
    /// <param name="terms">Receives the d20 first, then the bonus terms added by <paramref name="rollBonus"/>.</param>
    private AttackRoll RollAttack(RollMode mode, Func<int> rollBonus, List<RollTerm> terms)
    {
        int first = rollDie(20, null);
        AttackRoll roll;
        if (mode == RollMode.Normal)
        {
            roll = new AttackRoll(first, rollBonus());
        }
        else
        {
            int second = rollDie(20, null);
            int bonus = rollBonus();
            bool keepFirst = mode == RollMode.Advantage ? first >= second : first <= second;
            roll = keepFirst
                ? new AttackRoll(first, bonus, mode, second)
                : new AttackRoll(second, bonus, mode, first);
        }

        terms.Insert(0, new RollTerm
        {
            Sides = 20,
            Values = [roll.Die],
            Discarded = roll.OtherDie is int other ? [other] : [],
        });
        return roll;
    }

    /// <summary>
    ///  Rolls the dice and adds the fixed numbers of a segment. The factor only applies to dice.
    /// </summary>
    /// <param name="critical">True if <paramref name="diceFactor"/> includes a critical hit (for the detail).</param>
    /// <param name="damageType">Type the segment's dice belong to, null for an attack roll.</param>
    /// <param name="terms">Receives one term per dice group and per number.</param>
    private int Sum(List<Part> parts, int diceFactor, bool critical, string? damageType, List<RollTerm> terms)
    {
        int fixedValue = 0;
        foreach (var (part, source) in parts)
        {
            // Dice to roll
            if (IsInDiceFormat(part))
            {
                int indexD = part.IndexOf('d');
                int numDice = int.Parse(part[..indexD]);
                int numSides = int.Parse(part[(indexD + 1)..]);

                RollTerm term = RollDice(numDice, numSides, diceFactor, critical, damageType, source);
                terms.Add(term);
                fixedValue += term.Total;
            }
            // Otherwise a fixed number
            else
            {
                int number = int.Parse(part);
                terms.Add(new RollTerm { Sign = number < 0 ? -1 : 1, Values = [Math.Abs(number)], Source = source });
                fixedValue += number;
            }
        }
        return fixedValue;
    }

    private static bool IsInDiceFormat(string input)
    {
        return DiceFormat().IsMatch(input);
    }

    private RollTerm RollDice(int numDice, int numSides, int diceFactor, bool critical, string? damageType, string? source)
    {
        // Negative dice ("-1d6") are rolled like the others and subtracted.
        List<int> values = [];
        for (int i = 0; i < Math.Abs(numDice); i++)
        {
            values.Add(rollDie(numSides, damageType));
        }

        return new RollTerm
        {
            Sides = numSides,
            Sign = numDice < 0 ? -1 : 1,
            Values = values,
            Factor = diceFactor,
            Critical = critical && diceFactor > 1,
            Source = source,
        };
    }
}
