using MushafApp.Helpers;
using MushafApp.Models;
using MushafApp.ViewModels;

namespace MushafApp.Views.Pages;

public partial class HizbListPage : ContentPage
{
    public HizbListPage(HizbListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnHizbTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not HizbItem item)
            return;

        await Shell.Current.GoToAsync($"{Routes.MushafPage}?pageNumber={item.StartPage}");
    }
}