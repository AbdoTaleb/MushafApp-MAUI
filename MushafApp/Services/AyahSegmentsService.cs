using System.Text.Json;
using MushafApp.Models;

namespace MushafApp.Services;

public class AyahSegmentsService
{
    private string _currentReciterFile = "ayah-recitation-abdul-basit-abdul-samad-murattal-hafs-950.json";

    private Dictionary<string, AyahAudioSegmentModel>? _cache;


    public void SetReciter(string fileName)
    {
        _currentReciterFile = fileName;
        _cache = null; // 🔥 مهم جداً (إعادة تحميل)
    }
    public async Task<AyahAudioSegmentModel?> GetAyahAsync(int surah, int ayah)
    {
        await EnsureLoadedAsync();

        string key = $"{surah}:{ayah}";

        if (_cache is null)
            return null;

        return _cache.TryGetValue(key, out var value) ? value : null;
    }

    private async Task EnsureLoadedAsync()
    {
        if (_cache is not null)
            return;

        using var stream = await FileSystem.OpenAppPackageFileAsync($"Reciters/{_currentReciterFile}");
        using var reader = new StreamReader(stream);
        string json = await reader.ReadToEndAsync();

        var rawData = JsonSerializer.Deserialize<Dictionary<string, RawAyahAudioSegmentModel>>(json);
        _cache = new Dictionary<string, AyahAudioSegmentModel>();

        if (rawData is null)
            return;

        foreach (var item in rawData)
        {
            var raw = item.Value;

            var model = new AyahAudioSegmentModel
            {
                SurahNumber = raw.surah_number,
                AyahNumber = raw.ayah_number,
                AudioUrl = raw.audio_url ?? string.Empty,
                Duration = raw.duration,
                Segments = raw.segments?
                    .Where(x => x.Count >= 3)
                    .Select(x => new WordSegmentModel
                    {
                        WordIndex = x[0],
                        StartMs = x[1],
                        EndMs = x[2]
                    })
                    .ToList() ?? new List<WordSegmentModel>()
            };

            _cache[item.Key] = model;
        }
    }

    private class RawAyahAudioSegmentModel
    {
        public int surah_number { get; set; }
        public int ayah_number { get; set; }
        public string? audio_url { get; set; }
        public int? duration { get; set; }
        public List<List<int>>? segments { get; set; }
    }
}