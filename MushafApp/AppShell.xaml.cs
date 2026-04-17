using MushafApp.Helpers;
using MushafApp.Views.Pages;

namespace MushafApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(Routes.QuranPage, typeof(QuranPage));
        Routing.RegisterRoute(Routes.SurahListPage, typeof(SurahListPage));
        Routing.RegisterRoute(Routes.MushafPage, typeof(MushafPage));
        Routing.RegisterRoute(Routes.QuranIndexesPage, typeof(QuranIndexesPage));
        Routing.RegisterRoute(Routes.JuzListPage, typeof(JuzListPage));
        Routing.RegisterRoute(Routes.HizbListPage, typeof(HizbListPage));
        Routing.RegisterRoute(Routes.RubListPage, typeof(RubListPage));
        Routing.RegisterRoute(Routes.SettingsPage, typeof(SettingsPage));
    }
}