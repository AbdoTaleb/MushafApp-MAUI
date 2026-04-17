namespace MushafApp.Views.Pages;
using MushafApp.Helpers;

public partial class QuranIndexesPage : ContentPage
{
    public QuranIndexesPage()
    {
        InitializeComponent();
    }

    private async void OnJuzTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(Routes.JuzListPage);
    }

    private async void OnHizbTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(Routes.HizbListPage);
    }
    private async void OnRubTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(Routes.RubListPage);
    }
}