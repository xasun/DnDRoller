namespace DnDRoller.Dice;

/// <summary>
///  Part of a combined formula that comes from a bonus (see <see cref="FormulaRoller.Combine(string, IEnumerable{ValueTuple{string, string}}, List{FormulaSource})"/>):
///  the dice and numbers in it are labeled with the bonus name in the roll's detail.
/// </summary>
/// <param name="Start">Index of the first character in the combined formula.</param>
/// <param name="Length">Number of characters.</param>
/// <param name="Name">Name of the bonus ("Bless").</param>
public sealed record FormulaSource(int Start, int Length, string Name)
{
    public bool Contains(int index) => index >= Start && index < Start + Length;
}
