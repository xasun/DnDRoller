namespace DnDRoller.UI;

/// <summary>
///  The webcam could not start, or stopped.
/// </summary>
/// <param name="Reason">
///  Name of the browser error: "NotFoundError" or "OverconstrainedError" (no camera, or not this one),
///  "NotAllowedError" (access denied), "NotReadableError" (used by another application), or "Ended" (unplugged).
/// </param>
/// <param name="Message">Technical message from the browser.</param>
public sealed class WebcamErrorEventArgs(string Reason, string Message) : EventArgs
{
    public string Reason { get; } = Reason;

    public string Message { get; } = Message;
}
