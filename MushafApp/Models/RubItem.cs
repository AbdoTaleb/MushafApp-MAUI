namespace MushafApp.Models;

public class RubItem
{
    public int Number { get; set; }

    public int JuzNumber { get; set; }

    public string JuzName { get; set; } = string.Empty;

    public int HizbNumber { get; set; }

    public int HizbInJuz { get; set; }

    public int RubInHizb { get; set; }

    public string StartSurahName { get; set; } = string.Empty;

    public int StartAyahNumber { get; set; }

    public string DisplayText { get; set; } = string.Empty;

    public int StartPage { get; set; }

    public int StartSurahNumber { get; set; }
}