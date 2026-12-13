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

    /// <summary>The six ability scores; null if not entered (all 10).</summary>
    public AbilityScores? Abilities { get; set; }

    /// <summary>Proficiency bonus entered by hand; null to calculate it from the level (<see cref="ProficiencyBonusValue"/>).</summary>
    public int? ProficiencyBonus { get; set; }

    /// <summary>Saving throws the character is proficient in. Missing = not proficient; null if none.</summary>
    public Dictionary<Ability, Proficiency>? SaveProficiencies { get; set; }

    /// <summary>Skills (by <see cref="Skill.Name"/>) the character is proficient in. Missing = not proficient; null if none.</summary>
    public Dictionary<string, Proficiency>? SkillProficiencies { get; set; }

    public List<Attack> Attacks { get; set; } = [];
    public List<Bonus> Bonuses { get; set; } = [];

    /// <summary>Proficiency bonus by level: 2 + (level − 1) / 4, so +2 at levels 1–4, +3 at 5–8… (level 1 if not entered).</summary>
    public static int CalculatedProficiencyBonus(int? level) => 2 + (Math.Max(level ?? 1, 1) - 1) / 4;

    /// <summary>Proficiency bonus used: entered by hand, or calculated from the level.</summary>
    [JsonIgnore]
    public int ProficiencyBonusValue => ProficiencyBonus ?? CalculatedProficiencyBonus(Level);

    public int AbilityScore(Ability ability) => Abilities?[ability] ?? 10;

    public int AbilityModifier(Ability ability) => AbilityScores.Modifier(AbilityScore(ability));

    public Proficiency SaveProficiency(Ability ability) =>
        SaveProficiencies?.GetValueOrDefault(ability) ?? Proficiency.None;

    public Proficiency SkillProficiency(Skill skill) =>
        SkillProficiencies?.GetValueOrDefault(skill.Name) ?? Proficiency.None;

    /// <summary>Saving throw bonus: ability modifier + proficiency bonus if proficient (twice with expertise).</summary>
    public int SaveBonus(Ability ability) =>
        AbilityModifier(ability) + ProficiencyBonusValue * (int)SaveProficiency(ability);

    /// <summary>Skill bonus: modifier of the skill's ability + proficiency bonus if proficient (twice with expertise).</summary>
    public int SkillBonus(Skill skill) =>
        AbilityModifier(skill.Ability) + ProficiencyBonusValue * (int)SkillProficiency(skill);

    /// <summary>Only proficiencies are written to the file; none at all → null (no property).</summary>
    public void SetSaveProficiency(Ability ability, Proficiency proficiency)
    {
        SaveProficiencies = WithProficiency(SaveProficiencies, ability, proficiency, null);
    }

    public void SetSkillProficiency(Skill skill, Proficiency proficiency)
    {
        SkillProficiencies = WithProficiency(SkillProficiencies, skill.Name, proficiency, StringComparer.OrdinalIgnoreCase);
    }

    private static Dictionary<TKey, Proficiency>? WithProficiency<TKey>(Dictionary<TKey, Proficiency>? proficiencies,
        TKey key, Proficiency proficiency, IEqualityComparer<TKey>? comparer) where TKey : notnull
    {
        proficiencies ??= new(comparer);
        if (proficiency == Proficiency.None)
        {
            proficiencies.Remove(key);
        }
        else
        {
            proficiencies[key] = proficiency;
        }
        return proficiencies.Count == 0 ? null : proficiencies;
    }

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
