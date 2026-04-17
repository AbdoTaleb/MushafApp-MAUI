using System.Text.Json;
using MushafApp.Models;

namespace MushafApp.Services;

public class QuranIndexService
{
    private readonly MushafPageBuilderService _mushafPageBuilderService;

    public QuranIndexService(MushafPageBuilderService mushafPageBuilderService)
    {
        _mushafPageBuilderService = mushafPageBuilderService;
    }
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public List<JuzItem> GetJuzItems()
    {
        return new List<JuzItem>
        {
            new() { Number = 1, Title = "الجزء 1", StartPage = 1, SurahName = "الفاتحة", PreviewText = "الحمد", NameGlyph = "j001", NumberGlyph = "juz001" },
            new() { Number = 2, Title = "الجزء 2", StartPage = 22, SurahName = "البقرة", PreviewText = "سيقول", NameGlyph = "j002", NumberGlyph = "juz002" },
            new() { Number = 3, Title = "الجزء 3", StartPage = 42, SurahName = "البقرة", PreviewText = "تلك الرسل", NameGlyph = "j003", NumberGlyph = "juz003" },
            new() { Number = 4, Title = "الجزء 4", StartPage = 62, SurahName = "آل عمران", PreviewText = "كل الطعام", NameGlyph = "j004", NumberGlyph = "juz004" },
            new() { Number = 5, Title = "الجزء 5", StartPage = 82, SurahName = "النساء", PreviewText = "والمحصنات", NameGlyph = "j005", NumberGlyph = "juz005" },
            new() { Number = 6, Title = "الجزء 6", StartPage = 102, SurahName = "النساء", PreviewText = "لا يحب الله", NameGlyph = "j006", NumberGlyph = "juz006" },
            new() { Number = 7, Title = "الجزء 7", StartPage = 121, SurahName = "المائدة", PreviewText = "لتجدن", NameGlyph = "j007", NumberGlyph = "juz007" },
            new() { Number = 8, Title = "الجزء 8", StartPage = 142, SurahName = "الأنعام", PreviewText = "و لو أنا أنزلنا", NameGlyph = "j008", NumberGlyph = "juz008" },
            new() { Number = 9, Title = "الجزء 9", StartPage = 162, SurahName = "الأعراف", PreviewText = "قال الملأ", NameGlyph = "j009", NumberGlyph = "juz009" },
            new() { Number = 10, Title = "الجزء 10", StartPage = 182, SurahName = "الأنفال", PreviewText = "و اعلموا", NameGlyph = "j010", NumberGlyph = "juz010" },
            new() { Number = 11, Title = "الجزء 11", StartPage = 201, SurahName = "التوبة", PreviewText = "إنما السبيل", NameGlyph = "j011", NumberGlyph = "juz011" },
            new() { Number = 12, Title = "الجزء 12", StartPage = 222, SurahName = "هود", PreviewText = "وما من دابة", NameGlyph = "j012", NumberGlyph = "juz012" },
            new() { Number = 13, Title = "الجزء 13", StartPage = 242, SurahName = "يوسف", PreviewText = "وما أبرئ نفسي", NameGlyph = "j013", NumberGlyph = "juz013" },
            new() { Number = 14, Title = "الجزء 14", StartPage = 262, SurahName = "الحجر", PreviewText = "الر", NameGlyph = "j014", NumberGlyph = "juz014" },
            new() { Number = 15, Title = "الجزء 15", StartPage = 282, SurahName = "الإسراء", PreviewText = "سبحان الذي", NameGlyph = "j015", NumberGlyph = "juz015" },
            new() { Number = 16, Title = "الجزء 16", StartPage = 302, SurahName = "الكهف", PreviewText = "قال ألم", NameGlyph = "j016", NumberGlyph = "juz016" },
            new() { Number = 17, Title = "الجزء 17", StartPage = 322, SurahName = "الأنبياء", PreviewText = "اقترب للناس", NameGlyph = "j017", NumberGlyph = "juz017" },
            new() { Number = 18, Title = "الجزء 18", StartPage = 342, SurahName = "المؤمنون", PreviewText = "قد أفلح", NameGlyph = "j018", NumberGlyph = "juz018" },
            new() { Number = 19, Title = "الجزء 19", StartPage = 362, SurahName = "الفرقان", PreviewText = "وقال الذين", NameGlyph = "j019", NumberGlyph = "juz019" },
            new() { Number = 20, Title = "الجزء 20", StartPage = 382, SurahName = "النمل", PreviewText = "فما كان", NameGlyph = "j020", NumberGlyph = "juz020" },
            new() { Number = 21, Title = "الجزء 21", StartPage = 402, SurahName = "العنكبوت", PreviewText = "ولا تجادلوا", NameGlyph = "j021", NumberGlyph = "juz021" },
            new() { Number = 22, Title = "الجزء 22", StartPage = 422, SurahName = "الأحزاب", PreviewText = "ومن يقنت", NameGlyph = "j022", NumberGlyph = "juz022" },
            new() { Number = 23, Title = "الجزء 23", StartPage = 442, SurahName = "يس", PreviewText = "وما أنزلنا على قومه", NameGlyph = "j023", NumberGlyph = "juz023" },
            new() { Number = 24, Title = "الجزء 24", StartPage = 462, SurahName = "الزمر", PreviewText = "فمن أظلم", NameGlyph = "j024", NumberGlyph = "juz024" },
            new() { Number = 25, Title = "الجزء 25", StartPage = 482, SurahName = "فصلت", PreviewText = "إليه يرد", NameGlyph = "j025", NumberGlyph = "juz025" },
            new() { Number = 26, Title = "الجزء 26", StartPage = 502, SurahName = "الأحقاف", PreviewText = "حم تنزيل", NameGlyph = "j026", NumberGlyph = "juz026" },
            new() { Number = 27, Title = "الجزء 27", StartPage = 522, SurahName = "الذاريات", PreviewText = "قال فما خطبكم", NameGlyph = "j027", NumberGlyph = "juz027" },
            new() { Number = 28, Title = "الجزء 28", StartPage = 542, SurahName = "المجادلة", PreviewText = "قد سمع", NameGlyph = "j028", NumberGlyph = "juz028" },
            new() { Number = 29, Title = "الجزء 29", StartPage = 562, SurahName = "الملك", PreviewText = "تبارك", NameGlyph = "j029", NumberGlyph = "juz029" },
            new() { Number = 30, Title = "الجزء 30", StartPage = 582, SurahName = "النبأ", PreviewText = "عمّ يتساءلون", NameGlyph = "j030", NumberGlyph = "juz030" }
        };
    }

    public List<HizbItem> GetHizbItems()
    {
        return new List<HizbItem>
        {
            new() { Number = 1, Title = "الحزب 1", StartPage = 1, StartSurahName = "الفاتحة", StartAyahNumber = 1, DisplayText = "الفاتحة" },
            new() { Number = 2, Title = "الحزب 2", StartPage = 11, StartSurahName = "البقرة", StartAyahNumber = 75, DisplayText = "أفتطمعون" },
            new() { Number = 3, Title = "الحزب 3", StartPage = 22, StartSurahName = "البقرة", StartAyahNumber = 142, DisplayText = "سيقول" },
            new() { Number = 4, Title = "الحزب 4", StartPage = 32, StartSurahName = "البقرة", StartAyahNumber = 203, DisplayText = "واذكروا" },
            new() { Number = 5, Title = "الحزب 5", StartPage = 42, StartSurahName = "البقرة", StartAyahNumber = 253, DisplayText = "تلك الرسل" },
            new() { Number = 6, Title = "الحزب 6", StartPage = 51, StartSurahName = "آل عمران", StartAyahNumber = 18, DisplayText = "قل أؤنبئكم" },
            new() { Number = 7, Title = "الحزب 7", StartPage = 62, StartSurahName = "آل عمران", StartAyahNumber = 93, DisplayText = "كل الطعام" },
            new() { Number = 8, Title = "الحزب 8", StartPage = 72, StartSurahName = "آل عمران", StartAyahNumber = 164, DisplayText = "يستبشرون" },
            new() { Number = 9, Title = "الحزب 9", StartPage = 82, StartSurahName = "النساء", StartAyahNumber = 23, DisplayText = "والمحصنات" },
            new() { Number = 10, Title = "الحزب 10", StartPage = 92, StartSurahName = "النساء", StartAyahNumber = 83, DisplayText = "فما لكم" },
            new() { Number = 11, Title = "الحزب 11", StartPage = 102, StartSurahName = "النساء", StartAyahNumber = 148, DisplayText = "لا يحب الله" },
            new() { Number = 12, Title = "الحزب 12", StartPage = 112, StartSurahName = "المائدة", StartAyahNumber = 27, DisplayText = "واتل عليهم" },
            new() { Number = 13, Title = "الحزب 13", StartPage = 121, StartSurahName = "المائدة", StartAyahNumber = 90, DisplayText = "لتجدن" },
            new() { Number = 14, Title = "الحزب 14", StartPage = 132, StartSurahName = "الأنعام", StartAyahNumber = 36, DisplayText = "إنما يستجيب" },
            new() { Number = 15, Title = "الحزب 15", StartPage = 142, StartSurahName = "الأنعام", StartAyahNumber = 111, DisplayText = "ولو أننا" },
            new() { Number = 16, Title = "الحزب 16", StartPage = 151, StartSurahName = "الأعراف", StartAyahNumber = 10, DisplayText = "المص" },
            new() { Number = 17, Title = "الحزب 17", StartPage = 162, StartSurahName = "الأعراف", StartAyahNumber = 88, DisplayText = "قال الملأ" },
            new() { Number = 18, Title = "الحزب 18", StartPage = 173, StartSurahName = "الأعراف", StartAyahNumber = 168, DisplayText = "وإذ نتقنا" },
            new() { Number = 19, Title = "الحزب 19", StartPage = 182, StartSurahName = "الأنفال", StartAyahNumber = 41, DisplayText = "واعلموا" },
            new() { Number = 20, Title = "الحزب 20", StartPage = 192, StartSurahName = "التوبة", StartAyahNumber = 34, DisplayText = "إن كثيرا" },
            new() { Number = 21, Title = "الحزب 21", StartPage = 201, StartSurahName = "التوبة", StartAyahNumber = 93, DisplayText = "إنما السبيل" },
            new() { Number = 22, Title = "الحزب 22", StartPage = 212, StartSurahName = "يونس", StartAyahNumber = 31, DisplayText = "للذين أحسنوا" },
            new() { Number = 23, Title = "الحزب 23", StartPage = 222, StartSurahName = "هود", StartAyahNumber = 6, DisplayText = "وما من دابة" },
            new() { Number = 24, Title = "الحزب 24", StartPage = 231, StartSurahName = "هود", StartAyahNumber = 90, DisplayText = "وإلى مدين" },
            new() { Number = 25, Title = "الحزب 25", StartPage = 242, StartSurahName = "يوسف", StartAyahNumber = 54, DisplayText = "وما أبرئ" },
            new() { Number = 26, Title = "الحزب 26", StartPage = 252, StartSurahName = "الرعد", StartAyahNumber = 22, DisplayText = "أفمن يعلم" },
            new() { Number = 27, Title = "الحزب 27", StartPage = 262, StartSurahName = "الحجر", StartAyahNumber = 1, DisplayText = "ربما" },
            new() { Number = 28, Title = "الحزب 28", StartPage = 272, StartSurahName = "النحل", StartAyahNumber = 43, DisplayText = "وقال الله" },
            new() { Number = 29, Title = "الحزب 29", StartPage = 282, StartSurahName = "الإسراء", StartAyahNumber = 1, DisplayText = "سبحان الذي" },
            new() { Number = 30, Title = "الحزب 30", StartPage = 292, StartSurahName = "الإسراء", StartAyahNumber = 101, DisplayText = "أولم يروا" },
            new() { Number = 31, Title = "الحزب 31", StartPage = 302, StartSurahName = "الكهف", StartAyahNumber = 83, DisplayText = "قال ألم أقل" },
            new() { Number = 32, Title = "الحزب 32", StartPage = 312, StartSurahName = "طه", StartAyahNumber = 9, DisplayText = "طه" },
            new() { Number = 33, Title = "الحزب 33", StartPage = 322, StartSurahName = "الأنبياء", StartAyahNumber = 1, DisplayText = "اقترب" },
            new() { Number = 34, Title = "الحزب 34", StartPage = 332, StartSurahName = "الحج", StartAyahNumber = 1, DisplayText = "يا أيها الناس" },
            new() { Number = 35, Title = "الحزب 35", StartPage = 342, StartSurahName = "المؤمنون", StartAyahNumber = 1, DisplayText = "قد أفلح" },
            new() { Number = 36, Title = "الحزب 36", StartPage = 352, StartSurahName = "النور", StartAyahNumber = 21, DisplayText = "لا تتبعوا" },
            new() { Number = 37, Title = "الحزب 37", StartPage = 362, StartSurahName = "الفرقان", StartAyahNumber = 21, DisplayText = "وقال الذين" },
            new() { Number = 38, Title = "الحزب 38", StartPage = 371, StartSurahName = "الشعراء", StartAyahNumber = 123, DisplayText = "قالوا أنؤمن" },
            new() { Number = 39, Title = "الحزب 39", StartPage = 382, StartSurahName = "النمل", StartAyahNumber = 59, DisplayText = "فما كان جواب" },
            new() { Number = 40, Title = "الحزب 40", StartPage = 392, StartSurahName = "القصص", StartAyahNumber = 51, DisplayText = "ولقد وصلنا" },
            new() { Number = 41, Title = "الحزب 41", StartPage = 402, StartSurahName = "العنكبوت", StartAyahNumber = 46, DisplayText = "ولا تجادلوا" },
            new() { Number = 42, Title = "الحزب 42", StartPage = 413, StartSurahName = "لقمان", StartAyahNumber = 16, DisplayText = "ومن يسلم" },
            new() { Number = 43, Title = "الحزب 43", StartPage = 422, StartSurahName = "الأحزاب", StartAyahNumber = 35, DisplayText = "ومن يقنت" },
            new() { Number = 44, Title = "الحزب 44", StartPage = 431, StartSurahName = "سبأ", StartAyahNumber = 37, DisplayText = "قل من يرزقكم" },
            new() { Number = 45, Title = "الحزب 45", StartPage = 442, StartSurahName = "يس", StartAyahNumber = 28, DisplayText = "وما أنزلنا" },
            new() { Number = 46, Title = "الحزب 46", StartPage = 451, StartSurahName = "الصافات", StartAyahNumber = 171, DisplayText = "فنبذناه" },
            new() { Number = 47, Title = "الحزب 47", StartPage = 462, StartSurahName = "الزمر", StartAyahNumber = 32, DisplayText = "فمن أظلم" },
            new() { Number = 48, Title = "الحزب 48", StartPage = 472, StartSurahName = "غافر", StartAyahNumber = 45, DisplayText = "ويا قوم" },
            new() { Number = 49, Title = "الحزب 49", StartPage = 482, StartSurahName = "فصلت", StartAyahNumber = 47, DisplayText = "إليه يرد" },
            new() { Number = 50, Title = "الحزب 50", StartPage = 491, StartSurahName = "الزخرف", StartAyahNumber = 36, DisplayText = "قال أولو جئتكم" },
            new() { Number = 51, Title = "الحزب 51", StartPage = 502, StartSurahName = "الأحقاف", StartAyahNumber = 1, DisplayText = "حم" },
            new() { Number = 52, Title = "الحزب 52", StartPage = 513, StartSurahName = "الفتح", StartAyahNumber = 6, DisplayText = "لقد رضي" },
            new() { Number = 53, Title = "الحزب 53", StartPage = 522, StartSurahName = "الذاريات", StartAyahNumber = 31, DisplayText = "قال فما خطبكم" },
            new() { Number = 54, Title = "الحزب 54", StartPage = 531, StartSurahName = "الرحمن", StartAyahNumber = 1, DisplayText = "الرحمن" },
            new() { Number = 55, Title = "الحزب 55", StartPage = 542, StartSurahName = "المجادلة", StartAyahNumber = 1, DisplayText = "قد سمع" },
            new() { Number = 56, Title = "الحزب 56", StartPage = 553, StartSurahName = "الصف", StartAyahNumber = 6, DisplayText = "يسبح لله" },
            new() { Number = 57, Title = "الحزب 57", StartPage = 562, StartSurahName = "الملك", StartAyahNumber = 1, DisplayText = "تبارك" },
            new() { Number = 58, Title = "الحزب 58", StartPage = 572, StartSurahName = "الجن", StartAyahNumber = 1, DisplayText = "قل أوحي" },
            new() { Number = 59, Title = "الحزب 59", StartPage = 582, StartSurahName = "النبأ", StartAyahNumber = 1, DisplayText = "عم يتساءلون" },
            new() { Number = 60, Title = "الحزب 60", StartPage = 591, StartSurahName = "الأعلى", StartAyahNumber = 1, DisplayText = "سبح اسم ربك الأعلى" }
        };
    }

    private List<RubItem>? _cachedRubs;

    public async Task<List<RubItem>> GetRubItemsAsync()
    {
        if (_cachedRubs != null)
            return _cachedRubs;

        await using var stream = await FileSystem.OpenAppPackageFileAsync("rubs_240_full.json");
        using var reader = new StreamReader(stream);
        var json = await reader.ReadToEndAsync();

        var data = JsonSerializer.Deserialize<RubDataFile>(json, _jsonOptions);
        var items = data?.Rubs ?? new List<RubItem>();

        foreach (var item in items)
        {
            int surahNumber = GetSurahNumberFromArabicName(item.StartSurahName ?? string.Empty);
            item.StartSurahNumber = surahNumber;

            if (surahNumber <= 0 || item.StartAyahNumber <= 0)
            {
                item.StartPage = 1;
                continue;
            }

            item.StartPage = await _mushafPageBuilderService
                .GetPageNumberForAyahAsync(surahNumber, item.StartAyahNumber);
        }

        _cachedRubs = items;

        return items;
    }



    private static int GetSurahNumberFromArabicName(string surahName)
    {
        return SurahNameToNumber.TryGetValue(NormalizeArabic(surahName), out int number)
            ? number
            : 0;
    }

    private static string NormalizeArabic(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        return text.Trim()
            .Replace("أ", "ا")
            .Replace("إ", "ا")
            .Replace("آ", "ا")
            .Replace("ٱ", "ا")
            .Replace("ى", "ي")
            .Replace("ة", "ه");
    }

    private static readonly Dictionary<string, int> SurahNameToNumber = new()
    {
        ["الفاتحه"] = 1,
        ["البقره"] = 2,
        ["ال عمران"] = 3,
        ["النساء"] = 4,
        ["المائده"] = 5,
        ["الانعام"] = 6,
        ["الاعراف"] = 7,
        ["الانفال"] = 8,
        ["التوبه"] = 9,
        ["يونس"] = 10,
        ["هود"] = 11,
        ["يوسف"] = 12,
        ["الرعد"] = 13,
        ["ابراهيم"] = 14,
        ["الحجر"] = 15,
        ["النحل"] = 16,
        ["الاسراء"] = 17,
        ["الكهف"] = 18,
        ["مريم"] = 19,
        ["طه"] = 20,
        ["الانبياء"] = 21,
        ["الحج"] = 22,
        ["المؤمنون"] = 23,
        ["النور"] = 24,
        ["الفرقان"] = 25,
        ["الشعراء"] = 26,
        ["النمل"] = 27,
        ["القصص"] = 28,
        ["العنكبوت"] = 29,
        ["الروم"] = 30,
        ["لقمان"] = 31,
        ["السجده"] = 32,
        ["الاحزاب"] = 33,
        ["سبا"] = 34,
        ["فاطر"] = 35,
        ["يس"] = 36,
        ["الصافات"] = 37,
        ["ص"] = 38,
        ["الزمر"] = 39,
        ["غافر"] = 40,
        ["فصلت"] = 41,
        ["الشوري"] = 42,
        ["الزخرف"] = 43,
        ["الدخان"] = 44,
        ["الجاثيه"] = 45,
        ["الاحقاف"] = 46,
        ["محمد"] = 47,
        ["الفتح"] = 48,
        ["الحجرات"] = 49,
        ["ق"] = 50,
        ["الذاريات"] = 51,
        ["الطور"] = 52,
        ["النجم"] = 53,
        ["القمر"] = 54,
        ["الرحمن"] = 55,
        ["الواقعه"] = 56,
        ["الحديد"] = 57,
        ["المجادله"] = 58,
        ["الحشر"] = 59,
        ["الممتحنه"] = 60,
        ["الصف"] = 61,
        ["الجمعه"] = 62,
        ["المنافقون"] = 63,
        ["التغابن"] = 64,
        ["الطلاق"] = 65,
        ["التحريم"] = 66,
        ["الملك"] = 67,
        ["القلم"] = 68,
        ["الحاقه"] = 69,
        ["المعارج"] = 70,
        ["نوح"] = 71,
        ["الجن"] = 72,
        ["المزمل"] = 73,
        ["المدثر"] = 74,
        ["القيامه"] = 75,
        ["الانسان"] = 76,
        ["المرسلات"] = 77,
        ["النبا"] = 78,
        ["النازعات"] = 79,
        ["عبس"] = 80,
        ["التكوير"] = 81,
        ["الانفطار"] = 82,
        ["المطففين"] = 83,
        ["الانشقاق"] = 84,
        ["البروج"] = 85,
        ["الطارق"] = 86,
        ["الاعلي"] = 87,
        ["الغاشيه"] = 88,
        ["الفجر"] = 89,
        ["البلد"] = 90,
        ["الشمس"] = 91,
        ["الليل"] = 92,
        ["الضحي"] = 93,
        ["الشرح"] = 94,
        ["التين"] = 95,
        ["العلق"] = 96,
        ["القدر"] = 97,
        ["البينه"] = 98,
        ["الزلزله"] = 99,
        ["العاديات"] = 100,
        ["القارعه"] = 101,
        ["التكاثر"] = 102,
        ["العصر"] = 103,
        ["الهمزه"] = 104,
        ["الفيل"] = 105,
        ["قريش"] = 106,
        ["الماعون"] = 107,
        ["الكوثر"] = 108,
        ["الكافرون"] = 109,
        ["النصر"] = 110,
        ["المسد"] = 111,
        ["الاخلاص"] = 112,
        ["الفلق"] = 113,
        ["الناس"] = 114
    };
    
}