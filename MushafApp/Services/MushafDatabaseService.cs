namespace MushafApp.Services;

public class MushafDatabaseService
{
    private const string LayoutDbFileName = "digital-khatt-15-lines.db";
    private const string WordsDbFileName = "digital-khatt-v2.db";

    private string? _layoutDbPath;
    private string? _wordsDbPath;

    public async Task<string> GetLayoutDatabasePathAsync()
    {
        if (!string.IsNullOrWhiteSpace(_layoutDbPath))
            return _layoutDbPath;

        _layoutDbPath = await CopyDatabaseToAppDataIfNeededAsync(LayoutDbFileName);
        return _layoutDbPath;
    }

    public async Task<string> GetWordsDatabasePathAsync()
    {
        if (!string.IsNullOrWhiteSpace(_wordsDbPath))
            return _wordsDbPath;

        _wordsDbPath = await CopyDatabaseToAppDataIfNeededAsync(WordsDbFileName);
        return _wordsDbPath;
    }

    private static async Task<string> CopyDatabaseToAppDataIfNeededAsync(string fileName)
    {
        string destinationPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

        if (File.Exists(destinationPath))
            return destinationPath;

        using var sourceStream = await FileSystem.OpenAppPackageFileAsync(fileName);
        using var destinationStream = File.Create(destinationPath);

        await sourceStream.CopyToAsync(destinationStream);

        return destinationPath;
    }
}