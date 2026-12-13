using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using DnDRoller.Models;

namespace DnDRoller.Persistence;

/// <summary>
///  Reads and writes character sheets as JSON.
/// </summary>
public static class CharacterStore
{
    public const string Extension = ".dndroller.json";

    private static readonly JsonSerializerOptions options = new()
    {
        // Human-readable and hand-editable file: indented, accents not escaped,
        // comments and trailing commas accepted when reading.
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private static readonly JsonNodeOptions nodeOptions = new() { PropertyNameCaseInsensitive = true };

    private static readonly JsonDocumentOptions documentOptions = new()
    {
        CommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    /// <summary>
    ///  Property names of the old French file format, and their current English names.
    /// </summary>
    private static readonly Dictionary<string, string> legacyNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Nom"] = nameof(Character.Name),
        ["Classe"] = nameof(Character.Class),
        ["Niveau"] = nameof(Character.Level),
        ["Attaques"] = nameof(Character.Attacks),
        ["Formule"] = nameof(Attack.Formula),
    };

    /// <exception cref="IOException">File not found or unreadable.</exception>
    /// <exception cref="JsonException">Invalid JSON.</exception>
    /// <exception cref="InvalidDataException">The JSON does not contain a character.</exception>
    public static Character Load(string path)
    {
        return Deserialize(File.ReadAllText(path));
    }

    public static void Save(Character character, string path)
    {
        // Write to a temporary file, then replace: if something fails,
        // the previous file stays intact.
        string tempPath = path + ".tmp";
        File.WriteAllText(tempPath, Serialize(character));
        File.Move(tempPath, path, overwrite: true);
    }

    public static string Serialize(Character character)
    {
        return JsonSerializer.Serialize(character, options);
    }

    public static Character Deserialize(string json)
    {
        JsonNode? node = JsonNode.Parse(json, nodeOptions, documentOptions);
        if (node is JsonObject root)
        {
            RenameLegacyProperties(root);
            if (root[nameof(Character.Attacks)] is JsonArray attacks)
            {
                foreach (JsonObject attack in attacks.OfType<JsonObject>())
                {
                    RenameLegacyProperties(attack);
                }
            }
        }

        Character character = node.Deserialize<Character>(options)
            ?? throw new InvalidDataException("The file does not contain a character.");

        // A hand-edited file may contain nulls: replace them.
        character.Name ??= "";
        character.Attacks ??= [];
        character.Attacks.RemoveAll(a => a is null);
        foreach (Attack attack in character.Attacks)
        {
            attack.Name ??= "";
            attack.Formula ??= "";
        }
        character.Bonuses ??= [];
        character.Bonuses.RemoveAll(b => b is null);
        foreach (Bonus bonus in character.Bonuses)
        {
            bonus.Name ??= "";
            bonus.Formula ??= "";
        }

        // Skill names typed by hand: any case. "None" entries are the same as missing ones.
        if (character.SkillProficiencies is { } skills)
        {
            // Indexer, not the copy constructor: "athletics" and "Athletics" both in the file must not throw.
            character.SkillProficiencies = new(StringComparer.OrdinalIgnoreCase);
            foreach (var (name, proficiency) in skills.Where(s => s.Value != Proficiency.None))
            {
                character.SkillProficiencies[name] = proficiency;
            }
        }
        if (character.SaveProficiencies is { } saves)
        {
            character.SaveProficiencies = new(saves.Where(s => s.Value != Proficiency.None));
        }
        if (character.SkillProficiencies?.Count == 0)
        {
            character.SkillProficiencies = null;
        }
        if (character.SaveProficiencies?.Count == 0)
        {
            character.SaveProficiencies = null;
        }

        return character;
    }

    /// <summary>
    ///  Renames French properties (old format) to their English names, unless the English one is already there.
    /// </summary>
    private static void RenameLegacyProperties(JsonObject obj)
    {
        foreach (var (key, value) in obj.ToList())
        {
            if (legacyNames.TryGetValue(key, out string? newName) && !obj.ContainsKey(newName))
            {
                obj.Remove(key);
                obj[newName] = value;
            }
        }
    }
}
