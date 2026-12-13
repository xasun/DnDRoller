namespace DnDRoller.Models;

/// <param name="Die">Result of the d20 kept.</param>
/// <param name="Bonus">Amount placed before the word "Attack" (dice not doubled by a critical hit).</param>
/// <param name="Mode">Normal, or advantage / disadvantage (two d20 rolled).</param>
/// <param name="OtherDie">The d20 discarded with advantage or disadvantage, null otherwise.</param>
public readonly record struct AttackRoll(int Die, int Bonus, RollMode Mode = RollMode.Normal, int? OtherDie = null)
{
    public int Total => Die + Bonus;
}
