using MushafApp.Helpers;

namespace MushafApp.Views.Pages;

public partial class QuranPage : ContentPage
{
    public QuranPage()
    {
        InitializeComponent();
    }

    private async void OnMushafTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(Routes.MushafPage);
    }

    private async void OnSurahsTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(Routes.SurahListPage);
    }

    private async void OnIndexesTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(Routes.QuranIndexesPage);
    }
}