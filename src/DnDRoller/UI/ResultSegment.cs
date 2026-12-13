namespace DnDRoller.UI;

/// <summary>
///  A piece of result text and its formatting in <c>rtbResult</c>.
/// </summary>
public readonly record struct ResultSegment(string Text, Color Color, bool Bold = false);
