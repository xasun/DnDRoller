using System.Text.Json.Serialization;

namespace DnDRoller.Models;

/// <summary>
///  Resource that is spent and recovered (Ki points, Rage, spell slots, Channel Divinity…): any name,
///  current and maximum values, like the hit points.
/// </summary>
public class Resource
{
    public string Name { get; set; } = "";

    /// <summary>Current value; null if not entered (then full: <see cref="Max"/>).</summary>
    public int? Current { get; set; }

    /// <summary>Maximum; null if not entered.</summary>
    public int? Max { get; set; }

    /// <summary>Current value, full (<see cref="Max"/>) when not entered.</summary>
    [JsonIgnore]
    public int Value => Current ?? Max ?? 0;
}
