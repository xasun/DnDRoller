namespace DnDRoller.Models;

/// <summary>
///  The six ability scores of a character (10 = average, modifier +0).
/// </summary>
public class AbilityScores
{
    public int Strength { get; set; } = 10;
    public int Dexterity { get; set; } = 10;
    public int Constitution { get; set; } = 10;
    public int Intelligence { get; set; } = 10;
    public int Wisdom { get; set; } = 10;
    public int Charisma { get; set; } = 10;

    public int this[Ability ability]
    {
        get => ability switch
        {
            Ability.Strength => Strength,
            Ability.Dexterity => Dexterity,
            Ability.Constitution => Constitution,
            Ability.Intelligence => Intelligence,
            Ability.Wisdom => Wisdom,
            Ability.Charisma => Charisma,
            _ => throw new ArgumentOutOfRangeException(nameof(ability)),
        };
        set
        {
            switch (ability)
            {
                case Ability.Strength: Strength = value; break;
                case Ability.Dexterity: Dexterity = value; break;
                case Ability.Constitution: Constitution = value; break;
                case Ability.Intelligence: Intelligence = value; break;
                case Ability.Wisdom: Wisdom = value; break;
                case Ability.Charisma: Charisma = value; break;
                default: throw new ArgumentOutOfRangeException(nameof(ability));
            }
        }
    }

    /// <summary>Modifier of a score: 16 → +3, 9 → -1.</summary>
    public static int Modifier(int score) => (int)Math.Floor((score - 10) / 2.0);
}
