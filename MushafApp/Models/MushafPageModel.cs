namespace MushafApp.Models;

public class MushafPageModel
{
    public int PageNumber { get; set; }

    public List<MushafLineModel> Lines { get; set; } = new();
}