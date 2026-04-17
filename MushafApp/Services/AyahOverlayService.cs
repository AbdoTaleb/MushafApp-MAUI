using System.Text.Json;
using MushafApp.Models;

namespace MushafApp.Services;

public class AyahOverlayService
{
    public async Task<PageOverlayModel?> LoadPageOverlayAsync(int pageNumber)
    {
        string fileName = $"Overlay/page_{pageNumber:D3}.json";

        using Stream stream = await FileSystem.OpenAppPackageFileAsync(fileName);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        return await JsonSerializer.DeserializeAsync<PageOverlayModel>(stream, options);
    }
}