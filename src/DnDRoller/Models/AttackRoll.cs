namespace DnDRoller.Models;

/// <param name="Die">Result of the d20.</param>
/// <param name="Bonus">Amount placed before the word "Attack" (dice not doubled by a critical hit).</param>
public readonly record struct AttackRoll(int Die, int Bonus)
{
    public int Total => Die + Bonus;
}
