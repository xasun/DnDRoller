namespace DnDRoller.UI;

/// <summary>
///  Draws a list line: the text on the left and the notes in gray, right-aligned (bookmarks and bonuses).
/// </summary>
internal static class NotesText
{
    private const TextFormatFlags Flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
        | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;

    public static void Draw(Graphics graphics, Rectangle area, Font font, string? text, string? notes, Color textColor, bool selected)
    {
        Color notesColor = selected ? SystemColors.HighlightText : SystemColors.GrayText;

        // Notes on a single line, limited to half the width.
        string oneLine = string.Join(" ", (notes ?? "")
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        int notesWidth = 0;
        if (oneLine.Length > 0)
        {
            notesWidth = Math.Min(TextRenderer.MeasureText(graphics, oneLine, font, area.Size, Flags).Width, area.Width / 2);
            var notesArea = new Rectangle(area.Right - notesWidth, area.Top, notesWidth, area.Height);
            TextRenderer.DrawText(graphics, oneLine, font, notesArea, notesColor, Flags | TextFormatFlags.Right);
        }

        var textArea = new Rectangle(area.Left, area.Top, area.Width - notesWidth - (notesWidth > 0 ? 12 : 0), area.Height);
        TextRenderer.DrawText(graphics, text ?? "", font, textArea, textColor, Flags);
    }
}
