namespace DnDRoller.Models;

/// <summary>
///  How one line of a result was reached: an attack roll, or one damage type (all its parts added up).
/// </summary>
/// <param name="Label">"Attack", or the damage type ("Radiant", "Healing", "Untyped"…).</param>
/// <param name="Total">The value shown in the result (a damage type below 0 is shown as 0).</param>
/// <param name="Terms">Dice and fixed numbers, in the order of the formula.</param>
public sealed record RollDetail(string Label, int Total, IReadOnlyList<RollTerm> Terms)
{
    /// <summary>True if the terms add up below 0 and the total was raised to 0.</summary>
    public bool RaisedToZero => Terms.Sum(t => t.Total) != Total;
}
