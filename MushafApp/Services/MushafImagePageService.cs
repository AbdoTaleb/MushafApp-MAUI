namespace MushafApp.Services;

public class MushafImagePageService
{
    public string GetPageImageFileName(int pageNumber)
    {
        return $"MushafPages/{pageNumber}.png";
    }
}