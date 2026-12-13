using System.Text.Json.Serialization;

namespace DnDRoller.Models;

/// <summary>
///  Character sheet saved in a .dndroller.json file.
/// </summary>
public class Character
{
    public string Name { get; set; } = "";
    public string? Class { get; set; }
    public int? Level { get; set; }

    /// <summary>Hit point maximum; null if not entered.</summary>
    public int? MaxHp { get; set; }

    /// <summary>Current hit points; null if not entered (then full: <see cref="MaxHp"/>).</summary>
    public int? CurrentHp { get; set; }

    /// <summary>Temporary hit points, lost first; null for none.</summary>
    public int? TempHp { get; set; }

    /// <summary>Armor Class, changes included (shield, Shield of Faith…); null if not entered.</summary>
    public int? ArmorClass { get; set; }

    public List<Attack> Attacks { get; set; } = [];
    public List<Bonus> Bonuses { get; set; } = [];

    /// <summary>Current hit points, full (<see cref="MaxHp"/>) when not entered.</summary>
    [JsonIgnore]
    public int Hp => CurrentHp ?? MaxHp ?? 0;

    /// <summary>
    ///  Takes damage: the temporary hit points are lost first, then the current ones, down to 0.
    /// </summary>
    public void TakeDamage(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        int temp = TempHp ?? 0;
        int fromTemp = Math.Min(temp, amount);
        TempHp = temp - fromTemp > 0 ? temp - fromTemp : null;
        CurrentHp = Math.Max(0, Hp - (amount - fromTemp));
    }

    /// <summary>
    ///  Heals: the current hit points go up, never above <see cref="MaxHp"/> (no limit if it is not entered).
    ///  Temporary hit points are not healed.
    /// </summary>
    public void Heal(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        int healed = Hp + amount;
        CurrentHp = MaxHp is int max ? Math.Min(max, healed) : healed;
    }
}
