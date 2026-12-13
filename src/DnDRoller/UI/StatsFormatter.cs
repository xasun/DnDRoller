using DnDRoller.Models;

namespace DnDRoller.UI;

/// <summary>
///  Hit points and Armor Class of a character, for the boxes over the webcam image.
/// </summary>
/// <param name="Hp">E.g. "HP 24 / 31 (+5)"; null if no hit points are entered.</param>
/// <param name="HpTotal">Current plus temporary hit points: the page animates the box when it changes.</param>
/// <param name="Ac">E.g. "AC 18"; null if no Armor Class is entered.</param>
public sealed record WebcamStats(string? Hp, int HpTotal, string? Ac);

public static class StatsFormatter
{
    /// <summary>Null if neither the hit points nor the Armor Class are entered.</summary>
    public static WebcamStats? ToStats(Character character)
    {
        string? hp = null;
        if (character.MaxHp is not null || character.CurrentHp is not null)
        {
            string max = character.EffectiveMaxHp is int m ? $" / {m}" : "";
            string temp = character.TempHp is int t and > 0 ? $" (+{t})" : "";
            hp = $"HP {character.Hp}{max}{temp}";
        }
        string? ac = character.ArmorClass is int a ? $"AC {a}" : null;
        return hp is null && ac is null ? null : new WebcamStats(hp, character.Hp + (character.TempHp ?? 0), ac);
    }
}
