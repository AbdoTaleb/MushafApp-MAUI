using System.Collections.ObjectModel;
using MushafApp.Models;
using MushafApp.Services;

namespace MushafApp.ViewModels;

public class RubListViewModel
{
    private readonly QuranIndexService _quranIndexService;

    public ObservableCollection<RubItem> RubItems { get; } = new();

    public RubListViewModel(QuranIndexService quranIndexService)
    {
        _quranIndexService = quranIndexService;
    }

    public async Task LoadAsync()
    {
        if (RubItems.Count > 0)
            return;

        var items = await _quranIndexService.GetRubItemsAsync();

        foreach (var item in items)
            RubItems.Add(item);
    }
}