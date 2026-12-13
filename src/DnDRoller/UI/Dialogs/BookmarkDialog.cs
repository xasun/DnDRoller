using DnDRoller.Models;

namespace DnDRoller.UI.Dialogs;

/// <summary>
///  Dialog that edits the three fields of a bookmark or a bonus: name, formula and notes.
/// </summary>
internal sealed class BookmarkDialog : Form
{
    private readonly TextBox txtName;
    private readonly TextBox txtFormula;
    private readonly TextBox txtNotes;

    private BookmarkDialog(string title, string name, string formula, string? notes)
    {
        Text = title;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 280);

        var lblName = new Label { Text = "Name:", AutoSize = true, Location = new Point(12, 15) };
        txtName = new TextBox { Text = name, Location = new Point(90, 12), Size = new Size(378, 23) };

        var lblFormula = new Label { Text = "Formula:", AutoSize = true, Location = new Point(12, 47) };
        txtFormula = new TextBox { Text = formula, Location = new Point(90, 44), Size = new Size(378, 23) };

        var lblNotes = new Label { Text = "Notes:", AutoSize = true, Location = new Point(12, 79) };
        txtNotes = new TextBox
        {
            Text = notes ?? "",
            Location = new Point(90, 76),
            Size = new Size(378, 150),
            Multiline = true,
            AcceptsReturn = true,
            ScrollBars = ScrollBars.Vertical,
        };

        var btnOk = new Button { Text = "OK", Location = new Point(312, 241), Size = new Size(75, 27) };
        var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(393, 241), Size = new Size(75, 27) };
        btnOk.Click += BtnOk_Click;

        Controls.AddRange([lblName, txtName, lblFormula, txtFormula, lblNotes, txtNotes, btnOk, btnCancel]);
        AcceptButton = btnOk;
        CancelButton = btnCancel;
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        if (txtName.Text.Trim().Length == 0 || txtFormula.Text.Trim().Length == 0)
        {
            MessageBox.Show(this, "Name and formula are required.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult = DialogResult.OK;
    }

    /// <summary>
    ///  Opens the dialog and applies the entered values to the attack.
    /// </summary>
    /// <returns>True if at least one field changed.</returns>
    public static bool Edit(IWin32Window owner, Attack attack)
    {
        if (!Ask(owner, "Edit bookmark", attack.Name, attack.Formula, attack.Notes, out var values)
            || values == (attack.Name, attack.Formula, attack.Notes))
        {
            return false;
        }

        (attack.Name, attack.Formula, attack.Notes) = values;
        return true;
    }

    /// <inheritdoc cref="Edit(IWin32Window, Attack)"/>
    public static bool Edit(IWin32Window owner, Bonus bonus)
    {
        if (!Ask(owner, "Edit bonus", bonus.Name, bonus.Formula, bonus.Notes, out var values)
            || values == (bonus.Name, bonus.Formula, bonus.Notes))
        {
            return false;
        }

        (bonus.Name, bonus.Formula, bonus.Notes) = values;
        return true;
    }

    /// <summary>
    ///  Asks for a new bonus, with empty fields (the formula is prefilled if given).
    /// </summary>
    /// <returns>The bonus, or null if cancelled.</returns>
    public static Bonus? AskNewBonus(IWin32Window owner, string formula)
    {
        return Ask(owner, "Add bonus", "", formula, null, out var values)
            ? new Bonus { Name = values.Name, Formula = values.Formula, Notes = values.Notes }
            : null;
    }

    /// <summary>
    ///  Opens the dialog. The values are trimmed; empty notes become null.
    /// </summary>
    /// <returns>False if cancelled.</returns>
    private static bool Ask(IWin32Window owner, string title, string name, string formula, string? notes,
        out (string Name, string Formula, string? Notes) values)
    {
        using var dialog = new BookmarkDialog(title, name, formula, notes);
        values = default;
        if (dialog.ShowDialog(owner) != DialogResult.OK)
        {
            return false;
        }

        string newNotes = dialog.txtNotes.Text.Trim();
        values = (dialog.txtName.Text.Trim(), dialog.txtFormula.Text.Trim(), newNotes.Length == 0 ? null : newNotes);
        return true;
    }
}
