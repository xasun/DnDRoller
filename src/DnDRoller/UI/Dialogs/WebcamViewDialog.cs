namespace DnDRoller.UI.Dialogs;

/// <summary>
///  Non-modal window that adjusts the webcam view (tilt and height of the virtual camera),
///  so the virtual floor matches the filmed table. Changes apply live: dice can be rolled while it is open.
/// </summary>
internal sealed class WebcamViewDialog : Form
{
    public const int MaxTilt = 45;
    public const int MinHeight = 50;
    public const int MaxHeight = 200;

    private readonly TrackBar tbTilt;
    private readonly TrackBar tbHeight;
    private readonly Label lblTiltValue;
    private readonly Label lblHeightValue;

    /// <summary>Raised on every change of a slider.</summary>
    public event EventHandler? ViewChanged;

    public WebcamViewDialog(int tilt, int height)
    {
        Text = "Webcam view";
        FormBorderStyle = FormBorderStyle.FixedToolWindow;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400, 214);

        var lblHelp = new Label
        {
            Text = "Adjust until the dice seem to lie on the filmed table. You can roll while this window is open.",
            Location = new Point(12, 9),
            AutoSize = true,
            MaximumSize = new Size(376, 0),
        };

        var lblTilt = new Label { Text = "Tilt:", AutoSize = true, Location = new Point(12, 68) };
        tbTilt = new TrackBar
        {
            Minimum = 0,
            Maximum = MaxTilt,
            TickFrequency = 5,
            Value = Math.Clamp(tilt, 0, MaxTilt),
            Location = new Point(70, 62),
            Size = new Size(260, 45),
        };
        lblTiltValue = new Label { AutoSize = true, Location = new Point(336, 68) };

        var lblHeight = new Label { Text = "Height:", AutoSize = true, Location = new Point(12, 118) };
        tbHeight = new TrackBar
        {
            Minimum = MinHeight,
            Maximum = MaxHeight,
            TickFrequency = 10,
            SmallChange = 5,
            LargeChange = 25,
            Value = Math.Clamp(height, MinHeight, MaxHeight),
            Location = new Point(70, 112),
            Size = new Size(260, 45),
        };
        lblHeightValue = new Label { AutoSize = true, Location = new Point(336, 118) };

        var btnReset = new Button { Text = "Reset", Location = new Point(232, 175), Size = new Size(75, 27) };
        var btnClose = new Button { Text = "Close", DialogResult = DialogResult.Cancel, Location = new Point(313, 175), Size = new Size(75, 27) };
        btnReset.Click += BtnReset_Click;
        btnClose.Click += (_, _) => Close();

        tbTilt.ValueChanged += TrackBar_ValueChanged;
        tbHeight.ValueChanged += TrackBar_ValueChanged;

        Controls.AddRange([lblHelp, lblTilt, tbTilt, lblTiltValue, lblHeight, tbHeight, lblHeightValue, btnReset, btnClose]);
        CancelButton = btnClose;
        UpdateLabels();
    }

    /// <summary>Tilt of the virtual camera in degrees: 0 = straight above the table.</summary>
    public int Tilt => tbTilt.Value;

    /// <summary>Height of the virtual camera in percent: 100 = normal, higher = smaller dice.</summary>
    public int ViewHeight => tbHeight.Value;

    private void BtnReset_Click(object? sender, EventArgs e)
    {
        tbTilt.Value = 0;
        tbHeight.Value = 100;
    }

    private void TrackBar_ValueChanged(object? sender, EventArgs e)
    {
        UpdateLabels();
        ViewChanged?.Invoke(this, EventArgs.Empty);
    }

    private void UpdateLabels()
    {
        lblTiltValue.Text = $"{tbTilt.Value}°";
        lblHeightValue.Text = $"{tbHeight.Value} %";
    }
}
