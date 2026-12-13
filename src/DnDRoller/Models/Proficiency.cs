using System.Text.Json.Serialization;

namespace DnDRoller.Models;

/// <summary>
///  Proficiency in a saving throw or a skill. Written by name in the file ("Proficient", "Expertise").
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<Proficiency>))]
public enum Proficiency
{
    /// <summary>Not proficient: ability modifier only.</summary>
    None,

    /// <summary>Ability modifier + proficiency bonus.</summary>
    Proficient,

    /// <summary>Ability modifier + twice the proficiency bonus.</summary>
    Expertise,
}
