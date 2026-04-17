using System.Text.Json;
using System.Text.Json.Serialization;
using MushafApp.Models;

namespace MushafApp.Services;

public class SurahMetadataService
{
    private const string FileName = "quran-metadata-surah-name.json";

    private List<Surah>? _cache;

    public async Task<List<Surah>> GetSurahsAsync()
    {
        if (_cache is not null)
            return _cache;

        using var stream = await FileSystem.OpenAppPackageFileAsync(FileName);
        using var reader = new StreamReader(stream);

        var json = await reader.ReadToEndAsync();

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var dictionary = JsonSerializer.Deserialize<Dictionary<string, SurahMetadataItem>>(json, options);

        if (dictionary is null || dictionary.Count == 0)
            return new List<Surah>();

        _cache = dictionary.Values
            .Select(item => new Surah
            {
                Id = item.Id,
                ArabicName = item.NameArabic,
                RevelationPlace = item.RevelationPlace,
                VersesCount = item.VersesCount,
                BismillahPre = item.BismillahPre
            })
            .OrderBy(s => s.Id)
            .ToList();

        return _cache;
    }

    // 👇 الجديد
    public async Task<Surah?> GetSurahByNumberAsync(int surahNumber)
    {
        var surahs = await GetSurahsAsync();
        return surahs.FirstOrDefault(s => s.Id == surahNumber);
    }

    private class SurahMetadataItem
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name_arabic")]
        public string NameArabic { get; set; } = string.Empty;

        [JsonPropertyName("revelation_place")]
        public string RevelationPlace { get; set; } = string.Empty;

        [JsonPropertyName("verses_count")]
        public int VersesCount { get; set; }

        [JsonPropertyName("bismillah_pre")]
        public bool BismillahPre { get; set; }
    }
}