namespace DnDRoller.UI.Dialogs;

/// <summary>
///  Small dialog that asks for a text (Windows Forms does not provide one).
/// </summary>
internal sealed class InputDialog : Form
{
    private readonly TextBox txtValue;

    private InputDialog(string title, string message, string value)
    {
        Text = title;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(420, 115);

        var lblMessage = new Label { Text = message, AutoSize = true, Location = new Point(12, 12) };
        txtValue = new TextBox { Text = value, Location = new Point(12, 36), Size = new Size(396, 23) };
        var btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(252, 76), Size = new Size(75, 27) };
        var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(333, 76), Size = new Size(75, 27) };

        Controls.AddRange([lblMessage, txtValue, btnOk, btnCancel]);
        AcceptButton = btnOk;
        CancelButton = btnCancel;
    }

    /// <returns>The text entered, trimmed, or null if the user cancels.</returns>
    public static string? Ask(IWin32Window owner, string title, string message, string value = "")
    {
        using var dialog = new InputDialog(title, message, value);
        return dialog.ShowDialog(owner) == DialogResult.OK ? dialog.txtValue.Text.Trim() : null;
    }
}
