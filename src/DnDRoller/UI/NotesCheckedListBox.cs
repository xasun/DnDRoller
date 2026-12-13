using System.ComponentModel;
using System.Windows.Forms.VisualStyles;

namespace DnDRoller.UI;

/// <summary>
///  CheckedListBox that also shows each item's notes in gray, right-aligned, like the bookmarks list.
/// </summary>
public class NotesCheckedListBox : CheckedListBox
{
    /// <summary>Gives the notes of an item (null or empty: none).</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<object, string?>? NotesOf { get; set; }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= Items.Count)
        {
            base.OnDrawItem(e);
            return;
        }

        object item = Items[e.Index];
        bool selected = (e.State & DrawItemState.Selected) != 0;
        Rectangle bounds = e.Bounds;

        using (var back = new SolidBrush(BackColor))
        {
            e.Graphics.FillRectangle(back, bounds);
        }

        // Check box on the left, as CheckedListBox draws it.
        Size glyph = CheckBoxRenderer.GetGlyphSize(e.Graphics, CheckBoxState.UncheckedNormal);
        var glyphLocation = new Point(bounds.Left + 1, bounds.Top + (bounds.Height - glyph.Height) / 2);
        CheckBoxState state = (GetItemCheckState(e.Index), Enabled) switch
        {
            (CheckState.Checked, true) => CheckBoxState.CheckedNormal,
            (CheckState.Checked, false) => CheckBoxState.CheckedDisabled,
            (CheckState.Indeterminate, true) => CheckBoxState.MixedNormal,
            (CheckState.Indeterminate, false) => CheckBoxState.MixedDisabled,
            (_, true) => CheckBoxState.UncheckedNormal,
            (_, false) => CheckBoxState.UncheckedDisabled,
        };
        CheckBoxRenderer.DrawCheckBox(e.Graphics, glyphLocation, state);

        // Text and notes after the box; only that part is highlighted when selected.
        var textBounds = new Rectangle(bounds.Left + glyph.Width + 3, bounds.Top, bounds.Width - glyph.Width - 3, bounds.Height);
        if (selected)
        {
            e.Graphics.FillRectangle(SystemBrushes.Highlight, textBounds);
        }

        Color textColor = !Enabled ? SystemColors.GrayText : selected ? SystemColors.HighlightText : ForeColor;
        NotesText.Draw(e.Graphics, Rectangle.Inflate(textBounds, -2, 0), Font, GetItemText(item), NotesOf?.Invoke(item), textColor, selected);

        if ((e.State & DrawItemState.Focus) != 0 && (e.State & DrawItemState.NoFocusRect) == 0)
        {
            ControlPaint.DrawFocusRectangle(e.Graphics, textBounds);
        }
    }
}
