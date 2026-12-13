namespace DnDRoller.UI;

/// <summary>
///  Separate window showing only the 3D area (webcam, dice, result text), for OBS "Window Capture".
///  Fixed 16:9 size and fixed title, so OBS finds it again at each start.
///  <see cref="MainForm"/> moves its <see cref="DiceTray"/> into it while it is open: one WebView2, one webcam.
/// </summary>
public sealed class WebcamWindow : Form
{
    /// <summary>Title OBS looks for: do not change it, or the players' OBS source must be set up again.</summary>
    public const string WindowTitle = "DnDRoller - Webcam";

    /// <summary>Client size in pixels: the usual 720p camera format.</summary>
    public static readonly Size ImageSize = new(1280, 720);

    public WebcamWindow()
    {
        Text = WindowTitle;
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = ImageSize;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.WindowsDefaultLocation;
        BackColor = Color.Black;
        Icon = AppIcon.Icon;
    }
}
