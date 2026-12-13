using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using DnDRoller.Dice;
using DnDRoller.Models;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace DnDRoller.UI;

/// <summary>
///  Area where the dice fall and roll in 3D.
///  Hosts the page <c>wwwroot/dice.html</c> (three.js + cannon-es) in a WebView2. The page simulates the throw,
///  reads the top face of each die and sends the values back: the result always matches the visible dice.
///  The background is the green tray or a webcam image, with the result written over it.
/// </summary>
public sealed class DiceTray : UserControl
{
    /// <summary>Most dice animated at once (a d100 counts for two). The others are rolled without animation.</summary>
    public const int MaxAnimatedDice = 20;

    private const string HostName = "dice.dndroller.local";
    private const string Origin = $"https://{HostName}";

    /// <summary>Felt color of the tray, also shown while the page loads.</summary>
    private static readonly Color FeltColor = ColorTranslator.FromHtml("#24513A");

    private static readonly Color AttackDieColor = ColorTranslator.FromHtml("#F1ECE0");

    private WebView2? webView;
    private Task<bool>? initialization;
    private TaskCompletionSource<bool>? pageReady;

    private int throwId;
    private TaskCompletionSource<int[]?>? rolled;
    private TaskCompletionSource<bool>? settled;
    private Action<int[]>? onRolled;
    private int rolledCount;

    /// <summary>Last value of <see cref="ShowStats"/>, sent again once the page is loaded.</summary>
    private WebcamStats? stats;

    /// <summary>The page found cameras (at start, and when one is plugged in or out). See <see cref="Cameras"/>.</summary>
    public event EventHandler? CamerasChanged;

    /// <summary>The webcam could not start, or stopped. The tray is back to the green background.</summary>
    public event EventHandler<WebcamErrorEventArgs>? WebcamFailed;

    /// <summary>Cameras found by the page, in its order.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<WebcamInfo> Cameras { get; private set; } = [];

    public DiceTray()
    {
        BackColor = FeltColor;
    }

    /// <summary>True once the 3D page has loaded.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsReady => initialization is { IsCompletedSuccessfully: true, Result: true };

    /// <summary>True for the dice the tray can show: d4, d6, d8, d10, d12, d20 and d100.</summary>
    public static bool CanThrow(int sides) => sides is 4 or 6 or 8 or 10 or 12 or 20 or 100;

    /// <summary>
    ///  Indices of the dice of <paramref name="dice"/> to animate: the supported ones, in order,
    ///  up to <see cref="MaxAnimatedDice"/> (a d100 is thrown as two d10).
    /// </summary>
    public static List<int> ChooseDiceToThrow(IReadOnlyList<PlannedDie> dice)
    {
        List<int> chosen = [];
        int count = 0;
        for (int i = 0; i < dice.Count; i++)
        {
            int bodies = dice[i].Sides == 100 ? 2 : 1;
            if (CanThrow(dice[i].Sides) && count + bodies <= MaxAnimatedDice)
            {
                chosen.Add(i);
                count += bodies;
            }
        }
        return chosen;
    }

    /// <summary>
    ///  Creates the WebView2 and loads the page. Safe to call several times.
    /// </summary>
    /// <returns>False if 3D is unavailable (WebView2 runtime missing, no WebGL…).</returns>
    public Task<bool> InitializeAsync() => initialization ??= InitializeCoreAsync();

    private async Task<bool> InitializeCoreAsync()
    {
        try
        {
            webView = new WebView2
            {
                Dock = DockStyle.Fill,
                DefaultBackgroundColor = FeltColor,
            };
            Controls.Add(webView);

            // The default data folder is next to the .exe, which may be read-only once installed.
            string userDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DnDRoller", "WebView2");
            var environment = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
            await webView.EnsureCoreWebView2Async(environment);

            CoreWebView2 core = webView.CoreWebView2;
            core.Settings.AreDevToolsEnabled = Debugger.IsAttached;
            core.Settings.AreDefaultContextMenusEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.Settings.IsZoomControlEnabled = false;
            core.Settings.AreBrowserAcceleratorKeysEnabled = false;
            core.SetVirtualHostNameToFolderMapping(HostName, PageFolder(), CoreWebView2HostResourceAccessKind.Deny);

            // The page is ours: allow it the camera without a browser prompt. Saved in the profile, the permission
            // also gives the camera names before the first use.
            core.PermissionRequested += Core_PermissionRequested;
            await core.Profile.SetPermissionStateAsync(
                CoreWebView2PermissionKind.Camera, Origin, CoreWebView2PermissionState.Allow);

            pageReady = new(TaskCreationOptions.RunContinuationsAsynchronously);
            core.WebMessageReceived += Core_WebMessageReceived;
            core.Navigate($"{Origin}/dice.html");

            if (!await CompletesWithinAsync(pageReady.Task, TimeSpan.FromSeconds(15)) || !pageReady.Task.Result)
            {
                return false;
            }

            // Set before the page was loaded: Post ignored it.
            core.PostWebMessageAsJson(JsonSerializer.Serialize(StatsMessage(stats, animate: false)));
            return true;
        }
        catch (Exception ex) when (ex is WebView2RuntimeNotFoundException or COMException
            or InvalidOperationException or IOException or UnauthorizedAccessException)
        {
            Debug.WriteLine($"3D dice unavailable: {ex}");
            return false;
        }
    }

    /// <summary>
    ///  Folder of the dice page: <c>wwwroot</c> next to the .exe, or, in the single-file release (no such folder),
    ///  the copy embedded in the .exe, written to %LocalAppData%\DnDRoller\wwwroot.
    /// </summary>
    private static string PageFolder()
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "wwwroot");
        if (Directory.Exists(folder))
        {
            return folder;
        }

        folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DnDRoller", "wwwroot");
        const string Prefix = "wwwroot/";
        Assembly assembly = Assembly.GetExecutingAssembly();
        foreach (string name in assembly.GetManifestResourceNames().Where(n => n.StartsWith(Prefix, StringComparison.Ordinal)))
        {
            string path = Path.Combine(folder, name[Prefix.Length..].Replace('/', Path.DirectorySeparatorChar));
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                using Stream source = assembly.GetManifestResourceStream(name)!;
                using FileStream target = File.Create(path);
                source.CopyTo(target);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Already written by another DnDRoller that is using it: that copy is kept.
                Debug.WriteLine($"Dice page file not written: {ex.Message}");
            }
        }
        return folder;
    }

    private void Core_PermissionRequested(object? sender, CoreWebView2PermissionRequestedEventArgs e)
    {
        if (e.PermissionKind == CoreWebView2PermissionKind.Camera
            && e.Uri.StartsWith(Origin + "/", StringComparison.OrdinalIgnoreCase))
        {
            e.State = CoreWebView2PermissionState.Allow;
        }
    }

    /// <summary>
    ///  Throws the dice and waits until they are still.
    /// </summary>
    /// <param name="dice">Dice to throw, all supported (see <see cref="ChooseDiceToThrow"/>).</param>
    /// <param name="onRolled">
    ///  Called with the values as soon as they are decided, while the dice still roll (the throw is simulated first).
    /// </param>
    /// <returns>
    ///  The value of each die, in the same order (1 to 100 for a d100), or null if 3D is unavailable.
    /// </returns>
    public async Task<int[]?> ThrowAsync(IReadOnlyList<PlannedDie> dice, Action<int[]>? onRolled = null)
    {
        if (!await InitializeAsync() || webView?.CoreWebView2 is not CoreWebView2 core)
        {
            return null;
        }

        int id = ++throwId;
        this.onRolled = onRolled;
        rolledCount = dice.Count;
        var rolledNow = rolled = new(TaskCreationOptions.RunContinuationsAsynchronously);
        var settledNow = settled = new(TaskCreationOptions.RunContinuationsAsynchronously);

        var message = new
        {
            type = "throw",
            id,
            dice = dice.Select(d => new { sides = d.Sides, color = ColorTranslator.ToHtml(DieColor(d)) }),
        };
        core.PostWebMessageAsJson(JsonSerializer.Serialize(message));

        // The page sends the values as soon as the throw is simulated, then "settled" when the animation ends.
        if (!await CompletesWithinAsync(rolledNow.Task, TimeSpan.FromSeconds(5))
            || rolledNow.Task.Result is not int[] values || values.Length != dice.Count)
        {
            // Too late: the caller rolls without the 3D dice, the values must not arrive afterwards.
            this.onRolled = null;
            return null;
        }

        // If the animation is not running (window minimized…), do not wait forever.
        await CompletesWithinAsync(settledNow.Task, TimeSpan.FromSeconds(5));
        return values;
    }

    /// <summary>
    ///  Waits for the task, at most <paramref name="timeout"/>: true if it ended in time.
    ///  Unlike Task.WhenAny with Task.Delay, the timer stops as soon as the task ends.
    /// </summary>
    private static async Task<bool> CompletesWithinAsync(Task task, TimeSpan timeout)
    {
        try
        {
            await task.WaitAsync(timeout);
            return true;
        }
        catch (TimeoutException)
        {
            return false;
        }
    }

    /// <summary>Shows the green tray and turns the webcam off.</summary>
    public void UseTray() => Post(new { type = "background", source = "tray" });

    /// <summary>
    ///  Shows the image of the given camera behind the dice (empty id: default camera).
    ///  On failure, <see cref="WebcamFailed"/> is raised.
    /// </summary>
    public void UseWebcam(string deviceId) => Post(new { type = "background", source = "webcam", deviceId });

    /// <summary>Webcam view: tilt of the camera (0 = straight above, up to 45°) and height (100 = normal dice size).</summary>
    public void SetWebcamView(int tiltDegrees, int heightPercent) =>
        Post(new { type = "view", tilt = tiltDegrees, height = heightPercent });

    /// <summary>Writes the result over the webcam image (as in the results box: same values, same colors).</summary>
    public void ShowResult(RollResult result) => Post(new
    {
        type = "result",
        lines = ResultFormatter.ToLines(result)
            .Select(l => new { text = l.Text, color = ColorTranslator.ToHtml(l.Color), bold = l.Bold }),
        critical = result.Critical,
    });

    /// <summary>Writes a free text over the webcam image, in place of the result (one line per line of text).</summary>
    public void ShowMessage(string message) => Post(new
    {
        type = "result",
        lines = message.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(text => new { text, color = ColorTranslator.ToHtml(DamageColors.Default), bold = true }),
        critical = false,
    });

    /// <summary>Removes the result written over the webcam image.</summary>
    public void ClearResult() => Post(new { type = "clearResult" });

    /// <summary>
    ///  Shows the hit points (bottom-left corner) and the Armor Class (bottom-right corner) over the webcam image,
    ///  until changed; null hides them. Unlike the result, <see cref="ClearResult"/> does not remove them.
    ///  With <paramref name="animate"/>, a change of the hit points flashes red (damage) or green (healing).
    /// </summary>
    public void ShowStats(WebcamStats? value, bool animate = false)
    {
        stats = value;
        Post(StatsMessage(value, animate));
    }

    private static object StatsMessage(WebcamStats? value, bool animate) =>
        new { type = "stats", hp = value?.Hp, hpTotal = value?.HpTotal, ac = value?.Ac, animate };

    /// <summary>
    ///  Sends a message once the page is loaded; ignored if 3D is unavailable, or never started
    ///  (nothing to show or turn off then).
    /// </summary>
    private async void Post(object message)
    {
        if (initialization is not null && await initialization && webView?.CoreWebView2 is CoreWebView2 core)
        {
            core.PostWebMessageAsJson(JsonSerializer.Serialize(message));
        }
    }

    private static Color DieColor(PlannedDie die)
    {
        if (die.DamageType is null)
        {
            return AttackDieColor;
        }

        Color color = DamageColors.For(die.DamageType);
        // Unknown types are black as text; a dark gray keeps the die's shading visible.
        return color.ToArgb() == DamageColors.Default.ToArgb() ? Color.FromArgb(0x30, 0x30, 0x30) : color;
    }

    /// <summary>
    ///  Raises an event after the WebView2 message handler returns: a handler may show a message box,
    ///  and WebView2 does not support a modal loop inside its own events.
    /// </summary>
    private void RaiseLater(Action raise)
    {
        if (!IsDisposed)
        {
            BeginInvoke(raise);
        }
    }

    private void Core_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(e.WebMessageAsJson);
            JsonElement root = document.RootElement;
            string? type = root.GetProperty("type").GetString();
            bool current = root.TryGetProperty("id", out JsonElement id) && id.GetInt32() == throwId;

            switch (type)
            {
                case "ready":
                    pageReady?.TrySetResult(true);
                    break;
                case "error":
                    Debug.WriteLine($"3D dice error: {root}");
                    pageReady?.TrySetResult(false);
                    rolled?.TrySetResult(null);
                    break;
                case "rolled" when current:
                    int[] values = [.. root.GetProperty("values").EnumerateArray().Select(v => v.GetInt32())];
                    if (values.Length == rolledCount)
                    {
                        onRolled?.Invoke(values);
                    }
                    rolled?.TrySetResult(values);
                    break;
                case "settled" when current:
                    settled?.TrySetResult(true);
                    break;
                case "cameras":
                    Cameras = [.. root.GetProperty("cameras").EnumerateArray().Select(c => new WebcamInfo(
                        c.GetProperty("id").GetString() ?? "", c.GetProperty("label").GetString() ?? "Camera"))];
                    RaiseLater(() => CamerasChanged?.Invoke(this, EventArgs.Empty));
                    break;
                case "webcamError":
                    var error = new WebcamErrorEventArgs(
                        root.GetProperty("reason").GetString() ?? "", root.GetProperty("message").GetString() ?? "");
                    RaiseLater(() => WebcamFailed?.Invoke(this, error));
                    break;
            }
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            Debug.WriteLine($"Invalid message from the 3D dice page: {ex.Message}");
        }
    }
}
