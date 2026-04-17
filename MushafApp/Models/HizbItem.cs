namespace MushafApp.Models;

public class HizbItem
{
    public int Number { get; set; }

    public string Title { get; set; } = string.Empty;

    public int StartPage { get; set; }

    public string StartSurahName { get; set; } = string.Empty;

    public int StartAyahNumber { get; set; }

    public string DisplayText { get; set; } = string.Empty;
}