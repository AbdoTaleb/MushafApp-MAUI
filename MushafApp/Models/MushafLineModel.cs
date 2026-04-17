using Microsoft.Maui.Controls;

namespace MushafApp.Models;

public class MushafLineModel
{
    public int LineNumber { get; set; }

    public string LineType { get; set; } = string.Empty;

    public bool IsCentered { get; set; }

    public int? SurahNumber { get; set; }
    public string Text { get; set; } = string.Empty;

    public List<MushafWordModel> Words { get; set; } = new();

    public bool IsSurahName => LineType == "surah_name";

    public bool IsBasmallah => LineType == "basmallah";

    public bool IsAyah => LineType == "ayah";

    public bool HasWords => Words is not null && Words.Count > 0;

    public Thickness Margin
    {
        get
        {
            if (IsSurahName)
                return new Thickness(0, 0, 0, 0);

            if (IsBasmallah)
                return new Thickness(0, 1, 0, 3);

            return new Thickness(0, 1, 0, 1);
        }
    }
}