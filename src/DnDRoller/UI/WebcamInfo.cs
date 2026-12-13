namespace DnDRoller.UI;

/// <summary>
///  A camera found by the 3D dice page.
/// </summary>
/// <param name="Id">Browser device id; empty when unknown (the default camera is then used).</param>
/// <param name="Label">Name shown to the user.</param>
public sealed record WebcamInfo(string Id, string Label);
