namespace DnDRoller.UI;

/// <summary>
///  A saving throw or a skill was clicked in the <see cref="CharacterSheetPanel"/>: roll d20 + <see cref="Bonus"/>.
/// </summary>
/// <param name="name">Shown in the result, e.g. "Athletics" or "Strength save".</param>
/// <param name="bonus">Bonus added to the d20.</param>
public sealed class SheetRollEventArgs(string name, int bonus) : EventArgs
{
    public string Name { get; } = name;

    public int Bonus { get; } = bonus;
}
