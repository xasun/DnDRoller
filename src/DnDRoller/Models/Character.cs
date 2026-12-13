namespace DnDRoller.Models;

/// <summary>
///  Character sheet saved in a .dndroller.json file.
/// </summary>
public class Character
{
    public string Name { get; set; } = "";
    public string? Class { get; set; }
    public int? Level { get; set; }
    public List<Attack> Attacks { get; set; } = [];
    public List<Bonus> Bonuses { get; set; } = [];
}
