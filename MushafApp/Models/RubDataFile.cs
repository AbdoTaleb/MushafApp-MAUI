namespace MushafApp.Models;

public class RubDataFile
{
    public string Source { get; set; } = string.Empty;

    public int Count { get; set; }

    public List<RubItem> Rubs { get; set; } = new();
}