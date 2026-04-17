using MushafApp.Helpers;
using MushafApp.Models;
using MushafApp.ViewModels;

namespace MushafApp.Views.Pages;

public partial class SurahListPage : ContentPage
{
    private readonly SurahListViewModel _viewModel = new();

    public SurahListPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }

    private async void OnSurahTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not Surah surah)
            return;

        await Shell.Current.GoToAsync($"{Routes.MushafPage}?surahNumber={surah.Id}");
    }

    private async void OnListenClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not Surah surah)
            return;

        await DisplayAlert("الاستماع", $"سيتم إضافة الاستماع لسورة {surah.ArabicName} قريبًا", "حسنًا");
    }
}