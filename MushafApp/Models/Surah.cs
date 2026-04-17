namespace MushafApp.Models;

public class Surah
{
    public int Id { get; set; }

    public string ArabicName { get; set; } = string.Empty;

    public string RevelationPlace { get; set; } = string.Empty;

    public int VersesCount { get; set; }

    public bool BismillahPre { get; set; }

    public bool IsMakki => RevelationPlace.Equals("makkah", StringComparison.OrdinalIgnoreCase);

    public string RevelationPlaceArabic
    {
        get
        {
            if (RevelationPlace.Equals("makkah", StringComparison.OrdinalIgnoreCase))
                return "مكية";

            if (RevelationPlace.Equals("madinah", StringComparison.OrdinalIgnoreCase))
                return "مدنية";

            return "غير محدد";
        }
    }
}