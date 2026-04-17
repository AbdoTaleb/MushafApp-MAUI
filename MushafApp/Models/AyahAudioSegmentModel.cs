namespace MushafApp.Models;

public class AyahAudioSegmentModel
{
    public int SurahNumber { get; set; }
    public int AyahNumber { get; set; }
    public string AudioUrl { get; set; } = string.Empty;
    public int? Duration { get; set; }
    public List<WordSegmentModel> Segments { get; set; } = new();
}

