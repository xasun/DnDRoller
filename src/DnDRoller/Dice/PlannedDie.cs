namespace DnDRoller.Dice;

/// <summary>
///  A die a formula will roll (see <see cref="FormulaRoller.PlanDice"/>).
/// </summary>
/// <param name="Sides">Number of sides (6 for a d6).</param>
/// <param name="DamageType">Damage type the die counts for ("Fire", "Untyped", "Healing"…), or null for an attack roll.</param>
public sealed record PlannedDie(int Sides, string? DamageType);
