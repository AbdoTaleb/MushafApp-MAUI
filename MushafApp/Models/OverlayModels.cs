namespace MushafApp.Models;

// يمثل مستطيل واحد (جزء من الآية)
public class AyahBoxModel
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
}

// يمثل آية كاملة (قد تحتوي عدة مستطيلات)
public class PageAyahOverlayModel
{
    public int Surah { get; set; }
    public int Ayah { get; set; }

    public List<AyahBoxModel> Boxes { get; set; } = new();
}

// يمثل الصفحة كاملة
public class PageOverlayModel
{
    public int Page { get; set; }

    public List<PageAyahOverlayModel> Ayahs { get; set; } = new();
}