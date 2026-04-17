using System.Collections.ObjectModel;
using MushafApp.Models;
using MushafApp.Services;

namespace MushafApp.ViewModels;

public class HizbListViewModel
{
    public ObservableCollection<HizbItem> HizbItems { get; }

    public HizbListViewModel(QuranIndexService quranIndexService)
    {
        HizbItems = new ObservableCollection<HizbItem>(quranIndexService.GetHizbItems());
    }
}