using DnDRoller.Models;

namespace DnDRoller.UI;

/// <summary>
///  Hit points and Armor Class of a character as one short line, for the box over the webcam image.
/// </summary>
public static class StatsFormatter
{
    /// <summary>
    ///  E.g. "HP 24 / 31 (+5) · AC 18", "HP 24 / 31", "AC 18"; null if neither is entered.
    /// </summary>
    public static string? ToText(Character character)
    {
        List<string> parts = [];
        if (character.MaxHp is not null || character.CurrentHp is not null)
        {
            string max = character.MaxHp is int m ? $" / {m}" : "";
            string temp = character.TempHp is int t and > 0 ? $" (+{t})" : "";
            parts.Add($"HP {character.Hp}{max}{temp}");
        }
        if (character.ArmorClass is int ac)
        {
            parts.Add($"AC {ac}");
        }
        return parts.Count == 0 ? null : string.Join(" · ", parts);
    }
}
