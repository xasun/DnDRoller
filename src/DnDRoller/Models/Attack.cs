namespace DnDRoller.Models;

/// <summary>
///  Saved attack (bookmark): a name and a dice formula.
/// </summary>
public class Attack
{
    public string Name { get; set; } = "";
    public string Formula { get; set; } = "";
    public string? Notes { get; set; }
}
