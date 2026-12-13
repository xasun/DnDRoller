using System.Reflection;

namespace DnDRoller.UI;

/// <summary>
///  Icon of DnDRoller (two red dice), for the windows. The same file is the .exe icon (ApplicationIcon in the .csproj).
/// </summary>
public static class AppIcon
{
    private static Icon? icon;

    /// <summary>Embedded Resources/DnDRoller.ico, loaded once.</summary>
    public static Icon Icon => icon ??= Load();

    private static Icon Load()
    {
        using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("DnDRoller.ico")
            ?? throw new InvalidOperationException("Embedded resource DnDRoller.ico is missing.");
        return new Icon(stream);
    }
}
