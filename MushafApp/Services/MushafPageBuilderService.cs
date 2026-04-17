using CommunityToolkit.Maui.Behaviors;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;
using MushafApp.Models;
using SQLite;

namespace MushafApp.Services;

public class MushafPageBuilderService
{
    private readonly MushafDatabaseService _databaseService;
    private readonly SurahMetadataService _surahMetadataService;

    private SQLiteAsyncConnection? _layoutConnection;
    private SQLiteAsyncConnection? _wordsConnection;

    private Dictionary<int, string>? _surahNamesCache;

    private readonly Dictionary<int, MushafPageModel> _pageCache = new();
    private readonly Dictionary<int, int> _firstPageForSurahCache = new();
    private readonly Dictionary<string, int> _ayahPageCache = new();

    public MushafPageBuilderService(
        MushafDatabaseService databaseService,
        SurahMetadataService surahMetadataService)
    {
        _databaseService = databaseService;
        _surahMetadataService = surahMetadataService;
    }

    

    public async Task<int> GetFirstPageForSurahAsync(int surahNumber)
    {
        try
        {
            if (_firstPageForSurahCache.TryGetValue(surahNumber, out var cachedPage))
                return cachedPage;

            var layoutConnection = await GetLayoutConnectionAsync();

            var surahNameResult = await layoutConnection.QueryAsync<PageNumberRow>(
                @"SELECT page_number
                  FROM pages
                  WHERE surah_number = ?
                    AND line_type = 'surah_name'
                  ORDER BY page_number
                  LIMIT 1",
                surahNumber);

            if (surahNameResult.Count > 0)
            {
                int pageNumber = surahNameResult[0].PageNumber;
                _firstPageForSurahCache[surahNumber] = pageNumber;
                return pageNumber;
            }

            var fallbackResult = await layoutConnection.QueryAsync<PageNumberRow>(
                @"SELECT page_number
                  FROM pages
                  WHERE surah_number = ?
                  ORDER BY page_number
                  LIMIT 1",
                surahNumber);

            int fallbackPage = fallbackResult.FirstOrDefault()?.PageNumber ?? 1;
            _firstPageForSurahCache[surahNumber] = fallbackPage;

            return fallbackPage;
        }
        catch (Exception ex)
        {
            throw new Exception($"GetFirstPageForSurahAsync failed for surah {surahNumber}", ex);
        }
    }

    public async Task<int> GetPageNumberForAyahAsync(int surahNumber, int ayahNumber)
    {
        try
        {
            string cacheKey = $"{surahNumber}:{ayahNumber}";

            if (_ayahPageCache.TryGetValue(cacheKey, out var cachedPage))
                return cachedPage;

            var layoutConnection = await GetLayoutConnectionAsync();
            var wordsConnection = await GetWordsConnectionAsync();

            var word = await wordsConnection.QueryAsync<WordIdRow>(
                @"SELECT id
                  FROM words
                  WHERE surah = ?
                    AND ayah = ?
                  ORDER BY id
                  LIMIT 1",
                surahNumber,
                ayahNumber);

            if (word.Count == 0)
            {
                _ayahPageCache[cacheKey] = 1;
                return 1;
            }

            int wordId = word[0].Id;

            var page = await layoutConnection.QueryAsync<PageNumberRow>(
                @"SELECT page_number
                  FROM pages
                  WHERE line_type = 'ayah'
                    AND first_word_id <= ?
                    AND last_word_id >= ?
                  LIMIT 1",
                wordId,
                wordId);

            int pageNumber = page.FirstOrDefault()?.PageNumber ?? 1;
            _ayahPageCache[cacheKey] = pageNumber;

            return pageNumber;
        }
        catch (Exception ex)
        {
            throw new Exception($"GetPageNumberForAyahAsync failed for surah {surahNumber}, ayah {ayahNumber}", ex);
        }
    }

    public async Task PreloadPageAsync(int pageNumber)
    {
        if (pageNumber < 1 || pageNumber > 604)
            return;

        if (_pageCache.ContainsKey(pageNumber))
            return;

        try
        {
            await BuildPageAsync(pageNumber);
        }
        catch
        {
            // Ignore preload errors
        }
    }

    public void ClearCaches()
    {
        _pageCache.Clear();
        _firstPageForSurahCache.Clear();
        _ayahPageCache.Clear();
        _surahNamesCache = null;
    }

    private async Task<SQLiteAsyncConnection> GetLayoutConnectionAsync()
    {
        if (_layoutConnection is not null)
            return _layoutConnection;

        string layoutDbPath = await _databaseService.GetLayoutDatabasePathAsync();
        _layoutConnection = new SQLiteAsyncConnection(layoutDbPath);

        return _layoutConnection;
    }

    private async Task<SQLiteAsyncConnection> GetWordsConnectionAsync()
    {
        if (_wordsConnection is not null)
            return _wordsConnection;

        string wordsDbPath = await _databaseService.GetWordsDatabasePathAsync();
        _wordsConnection = new SQLiteAsyncConnection(wordsDbPath);

        return _wordsConnection;
    }

    private async Task<Dictionary<int, string>> GetSurahNamesAsync()
    {
        if (_surahNamesCache is not null)
            return _surahNamesCache;

        var surahs = await _surahMetadataService.GetSurahsAsync();
        _surahNamesCache = surahs.ToDictionary(s => s.Id, s => s.ArabicName);

        return _surahNamesCache;
    }

    private class LayoutPageRow
    {
        [Column("page_number")]
        public int PageNumber { get; set; }

        [Column("line_number")]
        public int LineNumber { get; set; }

        [Column("line_type")]
        public string LineType { get; set; } = string.Empty;

        [Column("is_centered")]
        public int IsCentered { get; set; }

        [Column("first_word_id")]
        public int? FirstWordId { get; set; }

        [Column("last_word_id")]
        public int? LastWordId { get; set; }

        [Column("surah_number")]
        public int? SurahNumber { get; set; }
    }

    private class WordRow
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("location")]
        public string Location { get; set; } = string.Empty;

        [Column("surah")]
        public int Surah { get; set; }

        [Column("ayah")]
        public int Ayah { get; set; }

        [Column("word")]
        public int Word { get; set; }

        [Column("text")]
        public string Text { get; set; } = string.Empty;
    }

    private class WordIdRow
    {
        [Column("id")]
        public int Id { get; set; }
    }

    private class PageNumberRow
    {
        [Column("page_number")]
        public int PageNumber { get; set; }
    }

    public async Task<MushafPageModel?> BuildPageAsync(int pageNumber)
    {
        try
        {
            if (_pageCache.TryGetValue(pageNumber, out var cachedPage))
                return cachedPage;

            var layoutConnection = await GetLayoutConnectionAsync();
            var wordsConnection = await GetWordsConnectionAsync();
            var surahNames = await GetSurahNamesAsync();

            var layoutRows = await layoutConnection.QueryAsync<LayoutPageRow>(
                @"SELECT page_number, line_number, line_type, is_centered, first_word_id, last_word_id, surah_number
              FROM pages
              WHERE page_number = ?
              ORDER BY line_number",
                pageNumber);

            if (layoutRows is null || layoutRows.Count == 0)
                return null;

            int? minWordId = null;
            int? maxWordId = null;

            for (int i = 0; i < layoutRows.Count; i++)
            {
                var r = layoutRows[i];

                if (r.LineType != "ayah" || !r.FirstWordId.HasValue || !r.LastWordId.HasValue)
                    continue;

                if (!minWordId.HasValue || r.FirstWordId < minWordId)
                    minWordId = r.FirstWordId;

                if (!maxWordId.HasValue || r.LastWordId > maxWordId)
                    maxWordId = r.LastWordId;
            }

            List<WordRow> allWords = new();

            if (minWordId.HasValue && maxWordId.HasValue)
            {
                allWords = await wordsConnection.QueryAsync<WordRow>(
                    @"SELECT id, location, surah, ayah, word, text
                  FROM words
                  WHERE id >= ? AND id <= ?
                  ORDER BY id",
                    minWordId.Value,
                    maxWordId.Value);
            }

            var result = new MushafPageModel
            {
                PageNumber = pageNumber
            };

            int wordIndex = 0;

            foreach (var row in layoutRows)
            {
                var line = new MushafLineModel
                {
                    LineNumber = row.LineNumber,
                    LineType = row.LineType,
                    IsCentered = row.IsCentered == 1,
                    SurahNumber = row.SurahNumber
                };

                switch (row.LineType)
                {
                    case "surah_name":
                        if (row.SurahNumber.HasValue &&
                            surahNames.TryGetValue(row.SurahNumber.Value, out var surahName))
                        {
                            line.Text = surahName;
                        }
                        else
                        {
                            line.Text = string.Empty;
                        }
                        break;

                    case "basmallah":
                        line.Text = "﷽";
                        line.IsCentered = true;
                        break;

                    case "ayah":
                        if (row.FirstWordId.HasValue && row.LastWordId.HasValue && allWords.Count > 0)
                        {
                            var lineWords = new List<MushafWordModel>();

                            while (wordIndex < allWords.Count && allWords[wordIndex].Id < row.FirstWordId.Value)
                                wordIndex++;

                            int tempIndex = wordIndex;

                            while (tempIndex < allWords.Count && allWords[tempIndex].Id <= row.LastWordId.Value)
                            {
                                var w = allWords[tempIndex];

                                lineWords.Add(new MushafWordModel
                                {
                                    Id = w.Id,
                                    Location = w.Location,
                                    Surah = w.Surah,
                                    Ayah = w.Ayah,
                                    Word = w.Word,
                                    Text = w.Text
                                });

                                tempIndex++;
                            }

                            line.Words = lineWords;

                            if (lineWords.Count > 0)
                                line.Text = string.Join(" ", lineWords.Select(w => w.Text));
                        }
                        break;
                }

                result.Lines.Add(line);
            }

            if (_pageCache.Count > 20)
                _pageCache.Clear();

            _pageCache[pageNumber] = result;

            return result;
        }
        catch (Exception ex)
        {
            throw new Exception($"BuildPageAsync failed on page {pageNumber}", ex);
        }
    }

    public async Task<string> GetAyahTextAsync(int surahNumber, int ayahNumber)
    {
        try
        {
            var wordsConnection = await GetWordsConnectionAsync();

            var words = await wordsConnection.QueryAsync<WordRow>(
                @"SELECT id, location, surah, ayah, word, text
              FROM words
              WHERE surah = ?
                AND ayah = ?
              ORDER BY word",
                surahNumber,
                ayahNumber);

            if (words == null || words.Count == 0)
                return string.Empty;

            return string.Join(" ", words.Select(w => w.Text).Where(t => !string.IsNullOrWhiteSpace(t)));
        }
        catch (Exception ex)
        {
            throw new Exception($"GetAyahTextAsync failed for surah {surahNumber}, ayah {ayahNumber}", ex);
        }
    }
}