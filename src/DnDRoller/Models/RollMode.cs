namespace DnDRoller.Models;

/// <summary>
///  How the d20 of an attack roll is rolled.
/// </summary>
public enum RollMode
{
    /// <summary>One d20.</summary>
    Normal,

    /// <summary>Two d20, the highest is kept.</summary>
    Advantage,

    /// <summary>Two d20, the lowest is kept.</summary>
    Disadvantage,
}
