namespace DnDRoller.Models;

/// <summary>
///  Result of a formula: attack rolls (word "Attack") and checks (word "Check"), and damage by type.
/// </summary>
public sealed class RollResult
{
    /// <summary>
    ///  Types that heal instead of dealing damage: excluded from the total and never doubled by a critical hit.
    /// </summary>
    private static readonly HashSet<string> HealTypes = new(StringComparer.OrdinalIgnoreCase) { "Heal", "Healing", "Soin" };

    /// <summary>Attack rolls and checks (<see cref="AttackRoll.IsCheck"/>), in the order of the formula.</summary>
    public List<AttackRoll> Attacks { get; } = [];

    /// <summary>
    ///  Name shown instead of "Check" for the checks, e.g. "Athletics" or "Strength save" when rolled from the sheet.
    ///  Set by the caller; null shows "Check".
    /// </summary>
    public string? CheckName { get; set; }

    /// <summary>Damage (and healing) by type, in the order they appear in the formula.</summary>
    public Dictionary<string, int> Damage { get; } = [];

    /// <summary>
    ///  How each line was reached, die by die: the attack rolls (same order as <see cref="Attacks"/>),
    ///  then each damage type (same order as <see cref="Damage"/>).
    /// </summary>
    public List<RollDetail> Details { get; } = [];

    /// <summary>True if the damage dice were doubled (box checked or natural 20).</summary>
    public bool Critical { get; set; }

    /// <summary>Sum of the damage, healing excluded.</summary>
    public int TotalDamage => Damage.Where(d => !IsHeal(d.Key)).Sum(d => d.Value);

    /// <summary>True if the formula only contains healing (no damage type).</summary>
    public bool HealingOnly => Damage.Count > 0 && Damage.Keys.All(IsHeal);

    public static bool IsHeal(string type) => HealTypes.Contains(type.Trim());
}
