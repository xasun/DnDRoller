using System.Text.Json;

namespace DnDRoller.Persistence;

/// <summary>
///  Application settings, stored in %AppData%\DnDRoller\settings.json.
///  Read and write errors are ignored: the settings are not essential.
/// </summary>
public class AppSettings
{
    public string? LastFile { get; set; }

    /// <summary>"3D dice" box: throw the dice in 3D (true) or roll them instantly (false).</summary>
    public bool Dice3D { get; set; } = true;

    /// <summary>Background of the 3D dice: null for the green tray, otherwise the webcam's device id ("" = default camera).</summary>
    public string? Webcam { get; set; }

    /// <summary>Webcam view: tilt of the virtual camera in degrees (0 = straight above the table).</summary>
    public int WebcamTilt { get; set; }

    /// <summary>Webcam view: height of the virtual camera in percent (100 = normal; higher = smaller dice).</summary>
    public int WebcamHeight { get; set; } = 100;

    /// <summary>View > Show HP and AC on webcam: box with the character's hit points and Armor Class over the webcam image.</summary>
    public bool ShowStatsOnWebcam { get; set; } = true;

    /// <summary>View > Abilities: ability scores and proficiency bonus shown.</summary>
    public bool ShowAbilities { get; set; } = true;

    /// <summary>View > Saving throws shown.</summary>
    public bool ShowSaves { get; set; } = true;

    /// <summary>View > Skills shown.</summary>
    public bool ShowSkills { get; set; } = true;

    /// <summary>View > Resources shown.</summary>
    public bool ShowResources { get; set; } = true;

    private static readonly JsonSerializerOptions writeOptions = new() { WriteIndented = true };

    private static string Folder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DnDRoller");

    private static string FilePath => Path.Combine(Folder, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new();
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
        }

        return new();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, writeOptions));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }
}
