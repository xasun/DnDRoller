using System.Text.Json;
using DnDRoller.Dice;
using DnDRoller.Models;
using DnDRoller.Persistence;
using DnDRoller.UI.Dialogs;

namespace DnDRoller.UI;

public partial class MainForm : Form
{
    private const string FileFilter =
        "DnDRoller character (*.dndroller.json)|*.dndroller.json|JSON file (*.json)|*.json|All files (*.*)|*.*";

    private readonly AppSettings settings = AppSettings.Load();
    private Character character = new();
    private string? filePath;
    private bool isDirty;

    // True while code fills the controls: event handlers must then neither
    // mark the sheet as modified nor replace the formula.
    private bool isPopulating;

    public MainForm()
    {
        InitializeComponent();
        clbBonuses.NotesOf = item => (item as Bonus)?.Notes;
        Icon = AppIcon.Icon;
        diceTray.CamerasChanged += DiceTray_CamerasChanged;
        diceTray.WebcamFailed += DiceTray_WebcamFailed;
        CommitEditsOnBackgroundClick(this);

        isPopulating = true;
        mnuShowAbilities.Checked = settings.ShowAbilities;
        mnuShowSaves.Checked = settings.ShowSaves;
        mnuShowSkills.Checked = settings.ShowSkills;
        mnuShowResources.Checked = settings.ShowResources;
        isPopulating = false;
        ApplySheetSections();

        ShowCharacter();
    }

    /// <summary>
    ///  A NumericUpDown only takes the typed number when it loses the focus, and a click on the window's
    ///  background or on a label does not take it away: such a click now confirms the number and leaves the box.
    ///  It also unselects the selected resource of the sheet panel.
    /// </summary>
    private void CommitEditsOnBackgroundClick(Control parent)
    {
        parent.MouseDown += (_, _) =>
        {
            CommitPendingEdit();
            characterSheet.ClearResourceSelection();
        };
        foreach (Control child in parent.Controls)
        {
            if (child is Label or Panel or GroupBox)
            {
                CommitEditsOnBackgroundClick(child);
            }
        }
    }

    private void CommitPendingEdit()
    {
        if (ActiveControl is NumericUpDown nud)
        {
            // Reading Value parses the typed text and raises ValueChanged if it changed.
            _ = nud.Value;
            ActiveControl = null;
        }
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        // Always opens on the green tray: the webcam is only turned on when the player chooses it.
        // The view (tilt, height) stays remembered.
        settings.Webcam = null;

        // Raises CheckedChanged, which shows the 3D area and loads it.
        RefreshBackgroundChoices();
        cbDice3D.Checked = settings.Dice3D;
        mnuShowStats.Checked = settings.ShowStatsOnWebcam;
        UpdateDiceTrayLayout();
        UpdateWebcamControls();

        if (settings.LastFile is string last && File.Exists(last))
        {
            OpenFile(last);
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!ConfirmDiscardChanges())
        {
            e.Cancel = true;
            return;
        }

        // Not owned (an owned window would stay above this one): close it here, it does not close by itself.
        webcamWindow?.Close();
    }

    #region Roll

    private void BtnRoll_Click(object sender, EventArgs e)
    {
        Roll();
    }

    /// <summary>
    ///  Any d20 roll not on the sheet: d20 + the bonus box, with Advantage / Disadvantage and the check part
    ///  of the active bonuses (Guidance), like a skill. E.g. "d20 17 (d20 12 + 5)".
    /// </summary>
    private void BtnD20_Click(object? sender, EventArgs e)
    {
        Roll($"{(int)nudD20Bonus.Value} Check", "d20");
    }

    /// <summary>Percentile roll, alone: "d100 47".</summary>
    private void BtnD100_Click(object? sender, EventArgs e)
    {
        Roll("1d100", "d100", plain: true);
    }

    // True while the 3D dice are rolling: other rolls are ignored until they stop.
    private bool isRolling;

    /// <param name="formulaText">Formula to roll instead of the input box (a saving throw or skill of the sheet).</param>
    /// <param name="checkName">Name shown instead of "Check" in the result (<see cref="RollResult.CheckName"/>).</param>
    /// <param name="plain">
    ///  Only the formula (the d100): no active bonus, and the Critical hit, x2 and Advantage / Disadvantage boxes
    ///  are ignored (Critical hit stays checked for the next roll).
    /// </param>
    private async void Roll(string? formulaText = null, string? checkName = null, bool plain = false)
    {
        if (isRolling)
        {
            return;
        }

        // Read the options now: the boxes may change while the dice roll.
        // The sources name the bonus each die comes from, in the detail of the result.
        List<FormulaSource> sources = [];
        // A check-only formula ("5 Check") only takes the check part of the bonuses (Guidance), not their damage.
        string formula = plain
            ? formulaText ?? rtbFormula.Text
            : FormulaRoller.Combine(formulaText ?? rtbFormula.Text,
                character.Bonuses.Where(b => b.Active).Select(b => (b.Name, b.Formula)), sources);
        bool critical = !plain && cbCrit.Checked;
        int multiplier = !plain && cbx2.Checked ? 2 : 1;
        RollMode mode = plain ? RollMode.Normal
            : cbAdvantage.Checked ? RollMode.Advantage
            : cbDisadvantage.Checked ? RollMode.Disadvantage
            : RollMode.Normal;
        if (!plain)
        {
            cbCrit.Checked = false;
        }

        RollResult? result;
        if (cbDice3D.Checked)
        {
            isRolling = true;
            btnRoll.Enabled = false;
            try
            {
                result = await RollWith3DDiceAsync(formula, critical, multiplier, mode, sources);
            }
            finally
            {
                isRolling = false;
                btnRoll.Enabled = true;
            }

            if (IsDisposed)
            {
                return;
            }
        }
        else
        {
            result = FormulaRoller.Default.TryRoll(formula, critical, multiplier, mode, sources);
        }

        if (result != null)
        {
            result.CheckName = checkName;
            PrependResult(ResultFormatter.ToSegments(result), ResultFormatter.ToDetailText(result));
            if (IsWebcamMode)
            {
                // Same moment as the results box: the text appears when the dice stop.
                diceTray.ShowResult(result);
            }
        }
    }

    /// <summary>
    ///  Throws the formula's dice in the 3D area and computes the result with the visible values.
    ///  Dice the area cannot show (d3, beyond <see cref="DiceTray.MaxAnimatedDice"/>…) stay random.
    /// </summary>
    private async Task<RollResult?> RollWith3DDiceAsync(string formula, bool critical, int multiplier, RollMode mode,
        IReadOnlyList<FormulaSource> sources)
    {
        RollResult? RollWith(FormulaRoller roller) => roller.TryRoll(formula, critical, multiplier, mode, sources);

        if (FormulaRoller.PlanDice(formula, mode) is not { } plan)
        {
            return RollWith(FormulaRoller.Default);
        }

        List<int> thrown = DiceTray.ChooseDiceToThrow(plan);
        if (thrown.Count == 0)
        {
            return RollWith(FormulaRoller.Default);
        }

        RollResult? decided = null;
        bool isDecided = false;
        int[]? values = await diceTray.ThrowAsync([.. thrown.Select(i => plan[i])], values =>
        {
            // The values are known before the animation: compute the result now.
            var preset = new int?[plan.Count];
            for (int k = 0; k < thrown.Count; k++)
            {
                preset[thrown[k]] = values[k];
            }
            decided = RollWith(FormulaRoller.WithPresetDice(preset));
            isDecided = true;
        });

        if (isDecided)
        {
            return decided;
        }

        if (values is null && !diceTray.IsReady)
        {
            Disable3DDice();
        }
        return RollWith(FormulaRoller.Default);
    }

    /// <summary>Advantage and disadvantage cannot both be checked: checking one unchecks the other.</summary>
    private void CbAdvantage_CheckedChanged(object? sender, EventArgs e)
    {
        if (cbAdvantage.Checked)
        {
            cbDisadvantage.Checked = false;
        }
    }

    private void CbDisadvantage_CheckedChanged(object? sender, EventArgs e)
    {
        if (cbDisadvantage.Checked)
        {
            cbAdvantage.Checked = false;
        }
    }

    private async void CbDice3D_CheckedChanged(object? sender, EventArgs e)
    {
        settings.Dice3D = cbDice3D.Checked;
        settings.Save();
        UpdateDiceTrayLayout();

        if (!cbDice3D.Checked)
        {
            // Turns the webcam off while the area is hidden.
            webcamWindow?.Close();
            diceTray.UseTray();
            UpdateWebcamControls();
            return;
        }

        Task<bool> initialization = diceTray.InitializeAsync();
        ApplyBackground();
        if (!await initialization && !IsDisposed)
        {
            Disable3DDice();
        }
    }

    /// <summary>3D unavailable (WebView2 runtime missing, no WebGL…): back to instant rolls.</summary>
    private void Disable3DDice()
    {
        cbDice3D.Checked = false;
        cbDice3D.Enabled = false;
        cbDice3D.Text = "3D dice (unavailable)";
        UpdateWebcamControls();
    }

    /// <summary>
    ///  With 3D dice, the results box leaves room for the dice tray on its right;
    ///  without, it takes the whole width, as before.
    /// </summary>
    private void UpdateDiceTrayLayout()
    {
        // While the area is in the webcam window, lblTrayAway keeps its place (same bounds and anchors).
        Control slot = webcamWindow is null ? diceTray : lblTrayAway;
        diceTray.Visible = cbDice3D.Checked;
        lblTrayAway.Visible = cbDice3D.Checked && webcamWindow is not null;
        int right = cbDice3D.Checked ? slot.Left - 6 : slot.Right;
        rtbResult.Width = right - rtbResult.Left;
        btnClear.Left = rtbResult.Right - btnClear.Width;
    }

    #endregion

    #region Webcam

    /// <summary>First item of <c>cmbBackground</c>: the green tray. Compared by reference (a camera may have an empty id).</summary>
    private static readonly WebcamInfo TrayChoice = new("", "Green tray");

    private WebcamViewDialog? webcamViewDialog;

    /// <summary>The dice roll over the webcam image (as chosen; the webcam may still be starting).</summary>
    private bool IsWebcamMode => cbDice3D.Checked && settings.Webcam is not null;

    /// <summary>Shows the chosen background in the 3D area: green tray, or webcam with its view settings.</summary>
    private void ApplyBackground()
    {
        if (IsWebcamMode && settings.Webcam is string deviceId)
        {
            diceTray.SetWebcamView(settings.WebcamTilt, settings.WebcamHeight);
            diceTray.UseWebcam(deviceId);
        }
        else
        {
            diceTray.UseTray();
        }
        UpdateWebcamControls();
    }

    private void UpdateWebcamControls()
    {
        cmbBackground.Enabled = cbDice3D.Checked;
        mnuWebcamWindow.Enabled = cbDice3D.Checked;
        mnuWebcamOptions.Enabled = IsWebcamMode;
        btnClearOverlay.Enabled = IsWebcamMode;
        btnWebcamMessage.Enabled = IsWebcamMode;
        if (!IsWebcamMode)
        {
            webcamViewDialog?.Close();
        }
    }

    /// <summary>
    ///  Fills <c>cmbBackground</c>: the green tray, then the cameras found by the page, and selects the saved choice.
    /// </summary>
    private void RefreshBackgroundChoices()
    {
        isPopulating = true;
        try
        {
            cmbBackground.BeginUpdate();
            cmbBackground.Items.Clear();
            cmbBackground.Items.Add(TrayChoice);

            List<WebcamInfo> cameras = [.. diceTray.Cameras];
            if (cameras.Count == 0)
            {
                // Choosing it tries the default camera: if there is none, the user gets a clear message.
                cameras.Add(new WebcamInfo("", "Webcam (no camera found)"));
            }
            cmbBackground.Items.AddRange([.. cameras]);

            WebcamInfo selected = TrayChoice;
            if (settings.Webcam is string id)
            {
                selected = cameras.FirstOrDefault(c => c.Id == id) ?? new WebcamInfo(id, id.Length == 0 ? "Webcam (default)" : "Webcam");
                if (!cmbBackground.Items.Contains(selected))
                {
                    // Saved camera not listed (yet): keep it selected; if it is really missing, starting it fails.
                    cmbBackground.Items.Add(selected);
                }
            }
            cmbBackground.SelectedItem = selected;
            cmbBackground.EndUpdate();
        }
        finally
        {
            isPopulating = false;
        }
    }

    private void CmbBackground_Format(object? sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is WebcamInfo info)
        {
            e.Value = ReferenceEquals(info, TrayChoice) || info.Label.StartsWith("Webcam", StringComparison.OrdinalIgnoreCase)
                ? info.Label
                : $"Webcam: {info.Label}";
        }
    }

    private void CmbBackground_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (isPopulating)
        {
            return;
        }

        settings.Webcam = cmbBackground.SelectedItem is WebcamInfo info && !ReferenceEquals(info, TrayChoice)
            ? info.Id
            : null;
        settings.Save();
        ApplyBackground();
    }

    private void DiceTray_CamerasChanged(object? sender, EventArgs e)
    {
        RefreshBackgroundChoices();
    }

    /// <summary>
    ///  No camera, access denied, camera used by another application, or unplugged:
    ///  explains it and goes back to the green tray (the page already did).
    /// </summary>
    private void DiceTray_WebcamFailed(object? sender, WebcamErrorEventArgs e)
    {
        string message = e.Reason switch
        {
            "NotFoundError" or "OverconstrainedError" =>
                "No webcam was found. Check that it is plugged in, then choose it again.",
            "NotAllowedError" or "SecurityError" =>
                "Access to the webcam was denied.\n\nIn Windows, check Settings > Privacy & security > Camera: "
                + "camera access and \"Let desktop apps access your camera\" must be on.",
            "NotReadableError" or "AbortError" =>
                "The webcam is already used by another application (Discord, Teams, OBS…), or could not start.\n\n"
                + "Close that application, then choose the webcam again.",
            "Ended" => "The webcam was disconnected.",
            _ => $"The webcam could not start.\n\n{e.Message}",
        };

        settings.Webcam = null;
        settings.Save();
        RefreshBackgroundChoices();
        UpdateWebcamControls();

        MessageBox.Show(this, message + "\n\nThe dice are back on the green tray.", "Webcam",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void MnuWebcamOptions_Click(object? sender, EventArgs e)
    {
        if (webcamViewDialog is { IsDisposed: false })
        {
            webcamViewDialog.Activate();
            return;
        }

        // Non-modal: the player can roll while adjusting the view.
        var dialog = new WebcamViewDialog(settings.WebcamTilt, settings.WebcamHeight)
        {
            StartPosition = FormStartPosition.Manual,
            Location = diceTray.PointToScreen(Point.Empty),
        };
        dialog.ViewChanged += (_, _) =>
        {
            settings.WebcamTilt = dialog.Tilt;
            settings.WebcamHeight = dialog.ViewHeight;
            diceTray.SetWebcamView(dialog.Tilt, dialog.ViewHeight);
        };
        dialog.FormClosed += (_, _) =>
        {
            settings.Save();
            webcamViewDialog = null;
        };
        webcamViewDialog = dialog;
        dialog.Show(this);
    }

    private void BtnClearOverlay_Click(object? sender, EventArgs e)
    {
        diceTray.ClearResult();
    }

    /// <summary>Asks for a text and writes it over the webcam image, like a result (the next roll replaces it).</summary>
    private void BtnWebcamMessage_Click(object? sender, EventArgs e)
    {
        string? message = InputDialog.Ask(this, "Webcam message", "Text to show over the webcam:");
        if (!string.IsNullOrEmpty(message))
        {
            diceTray.ShowMessage(message);
        }
    }

    private WebcamWindow? webcamWindow;

    /// <summary>
    ///  Opens the webcam window for OBS and moves the 3D area into it: the same WebView2 keeps the webcam,
    ///  the dice and the result text. The dice are still thrown from here.
    /// </summary>
    private void MnuWebcamWindow_Click(object? sender, EventArgs e)
    {
        if (webcamWindow is { IsDisposed: false })
        {
            if (webcamWindow.WindowState == FormWindowState.Minimized)
            {
                webcamWindow.WindowState = FormWindowState.Normal;
            }
            webcamWindow.Activate();
            return;
        }

        var window = new WebcamWindow();
        window.FormClosing += (_, _) => ReturnDiceTray();
        webcamWindow = window;

        SuspendLayout();
        lblTrayAway.Bounds = diceTray.Bounds;
        diceTray.Parent = window;
        diceTray.Anchor = AnchorStyles.None;
        diceTray.Dock = DockStyle.Fill;
        UpdateDiceTrayLayout();
        ResumeLayout();

        window.Show();
    }

    /// <summary>
    ///  Puts the 3D area back in this form, before the webcam window is disposed (it would dispose the area with it).
    /// </summary>
    private void ReturnDiceTray()
    {
        if (webcamWindow is null)
        {
            return;
        }
        webcamWindow = null;

        SuspendLayout();
        diceTray.Parent = pnlMain;
        diceTray.Dock = DockStyle.None;
        diceTray.Bounds = lblTrayAway.Bounds;
        diceTray.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        UpdateDiceTrayLayout();
        ResumeLayout();
    }

    #endregion

    #region Results

    private Font? boldFont;

    /// <summary>
    ///  Lines of <c>rtbResult</c>, top to bottom: number of characters (with the "\n") and detail shown in a tooltip
    ///  (<see cref="ResultFormatter.ToDetailText"/>). <c>rtbResult</c> is read-only, so the text only changes here.
    /// </summary>
    private readonly List<(int Length, string Detail)> resultLines = [];

    /// <summary>Line of <see cref="resultLines"/> whose tooltip is shown, -1 for none.</summary>
    private int hoveredResultLine = -1;

    /// <summary>
    ///  Inserts the result at the top of <c>rtbResult</c> without touching the formatting of older results.
    ///  Reassigning <c>Text</c> would erase all colors.
    /// </summary>
    /// <param name="detail">Tooltip of the line: how each value was reached.</param>
    private void PrependResult(List<ResultSegment> segments, string detail)
    {
        boldFont ??= new Font(rtbResult.Font, FontStyle.Bold);

        int position = 0;
        void InsertText(string text, Color color, bool bold)
        {
            rtbResult.Select(position, 0);
            rtbResult.SelectionColor = color;
            rtbResult.SelectionFont = bold ? boldFont : rtbResult.Font;
            rtbResult.SelectedText = text;
            position += text.Length;
        }

        foreach (var segment in segments)
        {
            InsertText(segment.Text, segment.Color, segment.Bold);
        }
        InsertText("\n", DamageColors.Default, false);
        resultLines.Insert(0, (position, detail));
        HideResultDetail();

        rtbResult.Select(0, 0);
        rtbResult.ScrollToCaret();
    }

    private void BtnClear_Click(object sender, EventArgs e)
    {
        rtbResult.Clear();
        resultLines.Clear();
        HideResultDetail();
    }

    /// <summary>Shows the detail of the result under the mouse, older lines included.</summary>
    private void RtbResult_MouseMove(object? sender, MouseEventArgs e)
    {
        int line = ResultLineAt(e.Location);
        if (line == hoveredResultLine)
        {
            return;
        }

        HideResultDetail();
        if (line >= 0 && resultLines[line].Detail.Length > 0)
        {
            hoveredResultLine = line;
            // Below the mouse pointer, so it does not hide the line.
            resultToolTip.Show(resultLines[line].Detail, rtbResult, e.X, e.Y + Cursor.Size.Height * 3 / 4);
        }
    }

    private void RtbResult_MouseLeave(object? sender, EventArgs e)
    {
        HideResultDetail();
    }

    private void HideResultDetail()
    {
        hoveredResultLine = -1;
        resultToolTip.Hide(rtbResult);
    }

    /// <summary>Index in <see cref="resultLines"/> of the result at this point of <c>rtbResult</c>, -1 if none.</summary>
    private int ResultLineAt(Point point)
    {
        if (rtbResult.TextLength == 0)
        {
            return -1;
        }

        // Below the last line, the nearest character is returned: check that the point is on its line.
        int index = rtbResult.GetCharIndexFromPosition(point);
        Point position = rtbResult.GetPositionFromCharIndex(index);
        if (point.Y < position.Y || point.Y >= position.Y + rtbResult.Font.Height + 2)
        {
            return -1;
        }

        int start = 0;
        for (int i = 0; i < resultLines.Count; i++)
        {
            start += resultLines[i].Length;
            if (index < start)
            {
                return i;
            }
        }
        return -1;
    }

    #endregion

    #region Hit points and Armor Class

    private void NudHp_ValueChanged(object? sender, EventArgs e)
    {
        if (isPopulating)
        {
            return;
        }

        // 0 means "not entered" for the maximum and the temporary hit points (not written to the file).
        int? max = nudMaxHp.Value == 0 ? null : (int)nudMaxHp.Value;
        int current = (int)nudCurrentHp.Value;
        if (sender == nudMaxHp && character.MaxHp is null && max is not null && current == 0)
        {
            // Maximum entered for the first time: the character starts with full hit points.
            current = max.Value;
        }

        character.MaxHp = max;
        character.CurrentHp = max is null && current == 0 ? null : current;
        character.TempHp = nudTempHp.Value == 0 ? null : (int)nudTempHp.Value;
        HitPointsChanged();
    }

    /// <summary>Increase of the maximum (Heroes' Feast, Aid…): the current hit points follow it (see SetMaxHpBonus).</summary>
    private void NudMaxHpBonus_ValueChanged(object? sender, EventArgs e)
    {
        if (isPopulating)
        {
            return;
        }

        character.SetMaxHpBonus((int)nudMaxHpBonus.Value);
        HitPointsChanged();
    }

    private void NudAc_ValueChanged(object? sender, EventArgs e)
    {
        if (isPopulating)
        {
            return;
        }

        character.ArmorClass = nudAc.Value == 0 ? null : (int)nudAc.Value;
        MarkDirty();
        UpdateWebcamStats();
    }

    /// <summary>Removes the amount from the temporary hit points first, then from the current ones (down to 0).</summary>
    private void BtnDamage_Click(object? sender, EventArgs e)
    {
        character.TakeDamage((int)nudHpAmount.Value);
        HitPointsChanged();
    }

    /// <summary>Adds the amount to the current hit points, never above the maximum.</summary>
    private void BtnHeal_Click(object? sender, EventArgs e)
    {
        character.Heal((int)nudHpAmount.Value);
        HitPointsChanged();
    }

    private void HitPointsChanged()
    {
        ShowHitPoints();
        MarkDirty();
        UpdateWebcamStats(animate: true);
    }

    private void ShowHitPoints()
    {
        bool wasPopulating = isPopulating;
        isPopulating = true;
        try
        {
            SetValue(nudMaxHp, character.MaxHp ?? 0);
            SetValue(nudCurrentHp, character.Hp);
            SetValue(nudTempHp, character.TempHp ?? 0);
            SetValue(nudMaxHpBonus, character.MaxHpBonus ?? 0);
            SetValue(nudAc, character.ArmorClass ?? 0);
        }
        finally
        {
            isPopulating = wasPopulating;
        }
    }

    private static void SetValue(NumericUpDown control, int value)
    {
        control.Value = Math.Clamp(value, (int)control.Minimum, (int)control.Maximum);
    }

    /// <summary>
    ///  Boxes over the webcam image, "HP 24 / 31 (+5)" and "AC 18" (View > Show HP and AC on webcam).
    ///  <paramref name="animate"/>: the hit points were changed by the player (not by opening a file).
    /// </summary>
    private void UpdateWebcamStats(bool animate = false)
    {
        diceTray.ShowStats(settings.ShowStatsOnWebcam ? StatsFormatter.ToStats(character) : null, animate);
    }

    private void MnuShowStats_CheckedChanged(object? sender, EventArgs e)
    {
        settings.ShowStatsOnWebcam = mnuShowStats.Checked;
        settings.Save();
        UpdateWebcamStats();
    }

    #endregion

    #region Abilities, saving throws and skills

    /// <summary>Width of the sheet panel the window was last sized for (0 when hidden).</summary>
    private int sheetWidth;

    private void CharacterSheet_SheetChanged(object? sender, EventArgs e)
    {
        MarkDirty();
    }

    /// <summary>Rolls the clicked saving throw or skill: d20 + its bonus, with the Advantage / Disadvantage boxes.</summary>
    private void CharacterSheet_RollRequested(object? sender, SheetRollEventArgs e)
    {
        Roll($"{e.Bonus} Check", e.Name);
    }

    private void MnuSheetSection_CheckedChanged(object? sender, EventArgs e)
    {
        if (isPopulating)
        {
            return;
        }

        settings.ShowAbilities = mnuShowAbilities.Checked;
        settings.ShowSaves = mnuShowSaves.Checked;
        settings.ShowSkills = mnuShowSkills.Checked;
        settings.ShowResources = mnuShowResources.Checked;
        settings.Save();
        ApplySheetSections();
    }

    /// <summary>Shows the sections checked in the View menu; the panel is hidden when none is.</summary>
    private void ApplySheetSections()
    {
        characterSheet.ShowAbilities = mnuShowAbilities.Checked;
        characterSheet.ShowSaves = mnuShowSaves.Checked;
        characterSheet.ShowSkills = mnuShowSkills.Checked;
        characterSheet.ShowResources = mnuShowResources.Checked;
        characterSheet.Visible = characterSheet.HasVisibleSection;
        PerformLayout();
        FitWindowToSheet();
    }

    /// <summary>The panel's width follows its sections (and the window height, when they wrap into columns).</summary>
    private void CharacterSheet_SizeChanged(object? sender, EventArgs e)
    {
        FitWindowToSheet();
    }

    /// <summary>
    ///  Widens or narrows the window by the change of the panel's width, so the rest of the window keeps its size.
    ///  Not when maximized, and never wider than the screen.
    /// </summary>
    private void FitWindowToSheet()
    {
        // Not characterSheet.Visible: it stays false until the window is shown.
        int width = characterSheet.HasVisibleSection ? characterSheet.Width : 0;
        if (width == sheetWidth)
        {
            return;
        }

        int change = width - sheetWidth;
        sheetWidth = width;
        if (WindowState == FormWindowState.Normal)
        {
            // FromRectangle, not FromControl: also called from the constructor, before the window handle exists.
            Width = Math.Min(Width + change, Screen.FromRectangle(Bounds).WorkingArea.Width);
        }
    }

    #endregion

    #region Character: new, open, save

    private void MnuNew_Click(object? sender, EventArgs e)
    {
        if (!ConfirmDiscardChanges())
        {
            return;
        }

        character = new();
        filePath = null;
        isDirty = false;
        ShowCharacter();
    }

    private void MnuOpen_Click(object? sender, EventArgs e)
    {
        if (!ConfirmDiscardChanges())
        {
            return;
        }

        using OpenFileDialog dialog = new()
        {
            Title = "Open a character",
            Filter = FileFilter,
        };
        if (filePath != null)
        {
            dialog.InitialDirectory = Path.GetDirectoryName(filePath);
        }

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            OpenFile(dialog.FileName);
        }
    }

    private void MnuSave_Click(object? sender, EventArgs e)
    {
        Save();
    }

    private void MnuSaveAs_Click(object? sender, EventArgs e)
    {
        SaveAs();
    }

    private void MnuExit_Click(object? sender, EventArgs e)
    {
        // FormClosing asks for confirmation if the sheet has unsaved changes
        Close();
    }

    private void TxtCharacterName_TextChanged(object? sender, EventArgs e)
    {
        if (isPopulating)
        {
            return;
        }

        character.Name = txtCharacterName.Text;
        MarkDirty();
    }

    private void TxtClass_TextChanged(object? sender, EventArgs e)
    {
        if (isPopulating)
        {
            return;
        }

        character.Class = string.IsNullOrWhiteSpace(txtClass.Text) ? null : txtClass.Text.Trim();
        MarkDirty();
    }

    private void NudLevel_ValueChanged(object? sender, EventArgs e)
    {
        if (isPopulating)
        {
            return;
        }

        // 0 means "no level": the property is then not written to the file.
        character.Level = nudLevel.Value == 0 ? null : (int)nudLevel.Value;
        // The calculated proficiency bonus follows the level.
        characterSheet.RefreshBonuses();
        MarkDirty();
    }

    private void OpenFile(string path)
    {
        try
        {
            character = CharacterStore.Load(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            MessageBox.Show(this,
                $"Could not open \"{Path.GetFileName(path)}\".\n\n{ex.Message}",
                "Open", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        filePath = path;
        isDirty = false;
        RememberLastFile(path);
        ShowCharacter();
    }

    /// <returns>False if saving was cancelled or failed.</returns>
    private bool Save()
    {
        return filePath is null ? SaveAs() : SaveTo(filePath);
    }

    private bool SaveAs()
    {
        using SaveFileDialog dialog = new()
        {
            Title = "Save character",
            Filter = FileFilter,
            // The dialog handles the double extension ".dndroller.json" poorly: we add it ourselves.
            AddExtension = false,
            FileName = DefaultFileName(),
        };
        if (filePath != null)
        {
            dialog.InitialDirectory = Path.GetDirectoryName(filePath);
        }

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return false;
        }

        string path = dialog.FileName;
        if (!path.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
        {
            path += CharacterStore.Extension;
        }

        return SaveTo(path);
    }

    private bool SaveTo(string path)
    {
        try
        {
            CharacterStore.Save(character, path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this,
                $"Could not save \"{Path.GetFileName(path)}\".\n\n{ex.Message}",
                "Save", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        filePath = path;
        isDirty = false;
        RememberLastFile(path);
        UpdateTitle();
        return true;
    }

    /// <summary>
    ///  If there are unsaved changes, or if the character was never saved to a file,
    ///  offers to save it. An empty sheet (no name, no attack, no bonus) is ignored.
    /// </summary>
    /// <returns>True if we can continue (saved or discarded), false if the user cancels.</returns>
    private bool ConfirmDiscardChanges()
    {
        bool neverSaved = filePath is null && !IsEmpty(character);
        if (!isDirty && !neverSaved)
        {
            return true;
        }

        string question = neverSaved
            ? $"\"{DisplayName}\" has never been saved. Save it?"
            : $"Save changes to \"{DisplayName}\"?";
        DialogResult answer = MessageBox.Show(this, question,
            "DnDRoller", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

        return answer switch
        {
            DialogResult.Yes => Save(),
            DialogResult.No => true,
            _ => false,
        };
    }

    private void RememberLastFile(string path)
    {
        settings.LastFile = path;
        settings.Save();
    }

    private string DefaultFileName()
    {
        string name = string.Concat(character.Name.Split(Path.GetInvalidFileNameChars())).Trim();
        return (name.Length > 0 ? name : "character") + CharacterStore.Extension;
    }

    /// <summary>Sheet with no name, class, level, hit points, AC, attack or bonus: nothing to save.</summary>
    private static bool IsEmpty(Character p) =>
        string.IsNullOrWhiteSpace(p.Name) && string.IsNullOrWhiteSpace(p.Class) && p.Level is null
        && p.MaxHp is null && p.CurrentHp is null && p.TempHp is null && p.MaxHpBonus is null && p.ArmorClass is null
        && p.Abilities is null && p.ProficiencyBonus is null && p.InitiativeBonus is null && p.Resources is null && p.SaveProficiencies is null && p.SkillProficiencies is null
        && p.Attacks.Count == 0 && p.Bonuses.Count == 0;

    private string DisplayName => string.IsNullOrWhiteSpace(character.Name) ? "Unnamed" : character.Name;

    private void MarkDirty()
    {
        isDirty = true;
        UpdateTitle();
    }

    private void UpdateTitle()
    {
        Text = $"DnDRoller - {DisplayName}{(isDirty ? " *" : "")}";
    }

    private void ShowCharacter()
    {
        isPopulating = true;
        try
        {
            txtCharacterName.Text = character.Name;
            txtClass.Text = character.Class ?? "";
            nudLevel.Value = Math.Clamp(character.Level ?? 0, (int)nudLevel.Minimum, (int)nudLevel.Maximum);
            ShowHitPoints();
        }
        finally
        {
            isPopulating = false;
        }

        UpdateWebcamStats();
        characterSheet.ShowCharacter(character);
        RefreshBookmarks();
        RefreshBonuses();
        UpdateTitle();
    }

    #endregion

    #region Bookmarks

    private void BtnAddBookmark_Click(object? sender, EventArgs e)
    {
        string formula = rtbFormula.Text.Trim();
        if (formula.Length == 0)
        {
            MessageBox.Show(this, "Enter a formula first.", "Add bookmark",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string? name = InputDialog.Ask(this, "Add bookmark", $"Name of the attack \"{formula}\":");
        if (string.IsNullOrEmpty(name))
        {
            return;
        }

        var attack = new Attack { Name = name, Formula = formula };
        character.Attacks.Add(attack);
        MarkDirty();
        RefreshBookmarks(attack);
    }

    private void BtnEditBookmark_Click(object? sender, EventArgs e)
    {
        if (lbBookmarks.SelectedItem is not Attack attack)
        {
            return;
        }

        if (!BookmarkDialog.Edit(this, attack))
        {
            return;
        }

        MarkDirty();
        RefreshBookmarks(attack);
        rtbFormula.Text = attack.Formula;
    }

    private void BtnDeleteBookmark_Click(object? sender, EventArgs e)
    {
        DeleteSelectedBookmark();
    }

    private void DeleteSelectedBookmark()
    {
        if (lbBookmarks.SelectedItem is not Attack attack)
        {
            return;
        }

        DialogResult answer = MessageBox.Show(this, $"Delete bookmark \"{attack.Name}\"?",
            "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
        {
            return;
        }

        int index = character.Attacks.IndexOf(attack);
        character.Attacks.RemoveAt(index);
        MarkDirty();

        // Select the next bookmark (or the last one) so deletions can be chained.
        Attack? next = character.Attacks.Count == 0
            ? null
            : character.Attacks[Math.Min(index, character.Attacks.Count - 1)];
        RefreshBookmarks(next);
    }

    private void BtnMoveBookmarkUp_Click(object? sender, EventArgs e)
    {
        MoveSelectedBookmarkBy(-1);
    }

    private void BtnMoveBookmarkDown_Click(object? sender, EventArgs e)
    {
        MoveSelectedBookmarkBy(+1);
    }

    private void MoveSelectedBookmarkBy(int offset)
    {
        if (lbBookmarks.SelectedItem is Attack attack)
        {
            MoveBookmark(attack, character.Attacks.IndexOf(attack) + offset);
        }
    }

    /// <summary>
    ///  Moves the attack to the given position (clamped to the list) and keeps it selected.
    /// </summary>
    private void MoveBookmark(Attack attack, int newIndex)
    {
        int oldIndex = character.Attacks.IndexOf(attack);
        newIndex = Math.Clamp(newIndex, 0, character.Attacks.Count - 1);
        if (oldIndex < 0 || newIndex == oldIndex)
        {
            return;
        }

        character.Attacks.RemoveAt(oldIndex);
        character.Attacks.Insert(newIndex, attack);
        MarkDirty();
        RefreshBookmarks(attack);
    }

    private void RefreshBookmarks(Attack? toSelect = null)
    {
        isPopulating = true;
        try
        {
            lbBookmarks.BeginUpdate();
            lbBookmarks.Items.Clear();
            lbBookmarks.Items.AddRange([.. character.Attacks]);
            if (toSelect != null)
            {
                lbBookmarks.SelectedItem = toSelect;
            }
            lbBookmarks.EndUpdate();
        }
        finally
        {
            isPopulating = false;
        }

        UpdateBookmarkButtons();
    }

    private void UpdateBookmarkButtons()
    {
        bool hasSelection = lbBookmarks.SelectedItem is Attack;
        int index = lbBookmarks.SelectedIndex;
        btnEditBookmark.Enabled = hasSelection;
        btnDeleteBookmark.Enabled = hasSelection;
        btnMoveBookmarkUp.Enabled = hasSelection && index > 0;
        btnMoveBookmarkDown.Enabled = hasSelection && index < lbBookmarks.Items.Count - 1;
    }

    private void LbBookmarks_Format(object? sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is Attack attack)
        {
            e.Value = $"{attack.Name} — {attack.Formula}";
        }
    }

    /// <summary>
    ///  Draws "Name — Formula" on the left and the notes in gray, right-aligned.
    /// </summary>
    private void LbBookmarks_DrawItem(object? sender, DrawItemEventArgs e)
    {
        e.DrawBackground();
        if (e.Index < 0 || lbBookmarks.Items[e.Index] is not Attack attack)
        {
            return;
        }

        bool selected = (e.State & DrawItemState.Selected) != 0;
        Color textColor = selected ? SystemColors.HighlightText : e.ForeColor;
        NotesText.Draw(e.Graphics, Rectangle.Inflate(e.Bounds, -2, 0), e.Font ?? Font, lbBookmarks.GetItemText(attack), attack.Notes, textColor, selected);

        e.DrawFocusRectangle();
    }

    private void LbBookmarks_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateBookmarkButtons();
        if (!isPopulating && lbBookmarks.SelectedItem is Attack attack)
        {
            rtbFormula.Text = attack.Formula;
        }
    }

    private void LbBookmarks_MouseDoubleClick(object? sender, MouseEventArgs e)
    {
        int index = lbBookmarks.IndexFromPoint(e.Location);
        if (index != ListBox.NoMatches && lbBookmarks.Items[index] is Attack attack)
        {
            rtbFormula.Text = attack.Formula;
            Roll();
        }
    }

    private void LbBookmarks_KeyDown(object? sender, KeyEventArgs e)
    {
        // Alt+Up / Alt+Down: move the selected bookmark.
        if (e.Alt && e.KeyCode is Keys.Up or Keys.Down)
        {
            MoveSelectedBookmarkBy(e.KeyCode == Keys.Up ? -1 : +1);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Enter && lbBookmarks.SelectedItem is Attack attack)
        {
            rtbFormula.Text = attack.Formula;
            Roll();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Delete)
        {
            DeleteSelectedBookmark();
            e.Handled = true;
        }
    }

    // Drag and drop: dragging only starts after a small mouse move,
    // so that click and double-click still work.
    private Rectangle dragStartArea = Rectangle.Empty;

    private void LbBookmarks_MouseDown(object? sender, MouseEventArgs e)
    {
        dragStartArea = Rectangle.Empty;
        if (e.Button == MouseButtons.Left && lbBookmarks.IndexFromPoint(e.Location) != ListBox.NoMatches)
        {
            Size size = SystemInformation.DragSize;
            dragStartArea = new Rectangle(
                new Point(e.X - size.Width / 2, e.Y - size.Height / 2), size);
        }
    }

    private void LbBookmarks_MouseMove(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || dragStartArea.IsEmpty || dragStartArea.Contains(e.Location))
        {
            return;
        }

        dragStartArea = Rectangle.Empty;
        if (lbBookmarks.SelectedItem is Attack attack)
        {
            lbBookmarks.DoDragDrop(attack, DragDropEffects.Move);
        }
    }

    private void LbBookmarks_DragOver(object? sender, DragEventArgs e)
    {
        e.Effect = e.Data?.GetDataPresent(typeof(Attack)) == true ? DragDropEffects.Move : DragDropEffects.None;
    }

    private void LbBookmarks_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(typeof(Attack)) is not Attack attack)
        {
            return;
        }

        // Dropped below the last item: move it to the end.
        int index = lbBookmarks.IndexFromPoint(lbBookmarks.PointToClient(new Point(e.X, e.Y)));
        MoveBookmark(attack, index == ListBox.NoMatches ? character.Attacks.Count - 1 : index);
    }

    #endregion

    #region Bonuses

    private void BtnAddBonus_Click(object? sender, EventArgs e)
    {
        if (BookmarkDialog.AskNewBonus(this, "") is not Bonus bonus)
        {
            return;
        }

        // A new bonus is active: it was added to be used.
        bonus.Active = true;
        character.Bonuses.Add(bonus);
        MarkDirty();
        RefreshBonuses(bonus);
    }

    private void BtnEditBonus_Click(object? sender, EventArgs e)
    {
        if (clbBonuses.SelectedItem is Bonus bonus && BookmarkDialog.Edit(this, bonus))
        {
            MarkDirty();
            RefreshBonuses(bonus);
        }
    }

    private void BtnDeleteBonus_Click(object? sender, EventArgs e)
    {
        DeleteSelectedBonus();
    }

    private void DeleteSelectedBonus()
    {
        if (clbBonuses.SelectedItem is not Bonus bonus)
        {
            return;
        }

        DialogResult answer = MessageBox.Show(this, $"Delete bonus \"{bonus.Name}\"?",
            "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
        {
            return;
        }

        int index = character.Bonuses.IndexOf(bonus);
        character.Bonuses.RemoveAt(index);
        MarkDirty();

        Bonus? next = character.Bonuses.Count == 0
            ? null
            : character.Bonuses[Math.Min(index, character.Bonuses.Count - 1)];
        RefreshBonuses(next);
    }

    private void BtnMoveBonusUp_Click(object? sender, EventArgs e)
    {
        MoveSelectedBonusBy(-1);
    }

    private void BtnMoveBonusDown_Click(object? sender, EventArgs e)
    {
        MoveSelectedBonusBy(+1);
    }

    /// <summary>
    ///  Moves the selected bonus by the given offset (clamped to the list) and keeps it selected.
    /// </summary>
    private void MoveSelectedBonusBy(int offset)
    {
        if (clbBonuses.SelectedItem is not Bonus bonus)
        {
            return;
        }

        int oldIndex = character.Bonuses.IndexOf(bonus);
        int newIndex = Math.Clamp(oldIndex + offset, 0, character.Bonuses.Count - 1);
        if (oldIndex < 0 || newIndex == oldIndex)
        {
            return;
        }

        character.Bonuses.RemoveAt(oldIndex);
        character.Bonuses.Insert(newIndex, bonus);
        MarkDirty();
        RefreshBonuses(bonus);
    }

    private void RefreshBonuses(Bonus? toSelect = null)
    {
        isPopulating = true;
        try
        {
            clbBonuses.BeginUpdate();
            clbBonuses.Items.Clear();
            foreach (Bonus bonus in character.Bonuses)
            {
                clbBonuses.Items.Add(bonus, bonus.Active);
            }
            if (toSelect != null)
            {
                clbBonuses.SelectedItem = toSelect;
            }
            clbBonuses.EndUpdate();
        }
        finally
        {
            isPopulating = false;
        }

        UpdateBonusButtons();
    }

    private void UpdateBonusButtons()
    {
        bool hasSelection = clbBonuses.SelectedItem is Bonus;
        int index = clbBonuses.SelectedIndex;
        btnEditBonus.Enabled = hasSelection;
        btnDeleteBonus.Enabled = hasSelection;
        btnMoveBonusUp.Enabled = hasSelection && index > 0;
        btnMoveBonusDown.Enabled = hasSelection && index < clbBonuses.Items.Count - 1;
    }

    private void ClbBonuses_Format(object? sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is Bonus bonus)
        {
            e.Value = $"{bonus.Name} — {bonus.Formula}";
        }
    }

    /// <summary>
    ///  Checking a bonus adds it to the next rolls. Saved with the sheet, like the bookmarks.
    /// </summary>
    private void ClbBonuses_ItemCheck(object? sender, ItemCheckEventArgs e)
    {
        if (isPopulating || clbBonuses.Items[e.Index] is not Bonus bonus)
        {
            return;
        }

        bonus.Active = e.NewValue == CheckState.Checked;
        MarkDirty();
    }

    private void ClbBonuses_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateBonusButtons();
    }

    private void ClbBonuses_KeyDown(object? sender, KeyEventArgs e)
    {
        // Alt+Up / Alt+Down: move the selected bonus.
        if (e.Alt && e.KeyCode is Keys.Up or Keys.Down)
        {
            MoveSelectedBonusBy(e.KeyCode == Keys.Up ? -1 : +1);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Delete)
        {
            DeleteSelectedBonus();
            e.Handled = true;
        }
    }

    #endregion
}
