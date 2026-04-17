namespace MushafApp.Models;

public class JuzItem
{
    public int Number { get; set; }

    public string Title { get; set; } = string.Empty;

    public int StartPage { get; set; }

    public string SurahName { get; set; } = string.Empty;

    public string PreviewText { get; set; } = string.Empty;

    // These values are intended for QuranCommon font rendering
    public string NameGlyph { get; set; } = string.Empty;
    public string NumberGlyph { get; set; } = string.Empty;
}