using System.Collections.ObjectModel;
using MushafApp.Models;
using MushafApp.Services;

namespace MushafApp.ViewModels;

public class JuzListViewModel
{
    public ObservableCollection<JuzItem> JuzItems { get; }

    public JuzListViewModel(QuranIndexService quranIndexService)
    {
        JuzItems = new ObservableCollection<JuzItem>(quranIndexService.GetJuzItems());
    }
}