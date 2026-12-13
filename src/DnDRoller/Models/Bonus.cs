using System.Text.Json.Serialization;

namespace DnDRoller.Models;

/// <summary>
///  Bonus formula (Bless, Hex, Rage…): while it is active, it is added to the formula on every roll.
/// </summary>
public class Bonus
{
    public string Name { get; set; } = "";
    public string Formula { get; set; } = "";
    public string? Notes { get; set; }

    /// <summary>Box checked: added to the rolls. Only written to the file when true.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Active { get; set; }
}
