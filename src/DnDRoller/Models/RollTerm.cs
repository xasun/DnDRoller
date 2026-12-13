namespace DnDRoller.Models;

/// <summary>
///  One part of a roll's detail: dice of one kind (e.g. 3d6 rolled 4, 2 and 5) or a fixed number (e.g. 7).
/// </summary>
public sealed class RollTerm
{
    /// <summary>Number of sides of the dice, 0 for a fixed number.</summary>
    public int Sides { get; init; }

    /// <summary>-1 for negative dice or a negative number, 1 otherwise.</summary>
    public int Sign { get; init; } = 1;

    /// <summary>Value of each die kept, in rolling order; for a fixed number, its value without the sign.</summary>
    public List<int> Values { get; init; } = [];

    /// <summary>d20 discarded with advantage or disadvantage.</summary>
    public List<int> Discarded { get; init; } = [];

    /// <summary>Multiplier applied to the dice (critical hit and x2), 1 otherwise. Never applies to fixed numbers.</summary>
    public int Factor { get; init; } = 1;

    /// <summary>True if <see cref="Factor"/> includes the doubling of a critical hit.</summary>
    public bool Critical { get; init; }

    /// <summary>Name of the bonus this term comes from ("Bless"), null for the formula itself.</summary>
    public string? Source { get; init; }

    public bool IsDice => Sides > 0;

    /// <summary>Value of the term in the total, sign and factor applied.</summary>
    public int Total => Sign * Values.Sum() * Factor;
}
