using MushafApp.Helpers;
using MushafApp.Models;
using MushafApp.ViewModels;

namespace MushafApp.Views.Pages;

public partial class JuzListPage : ContentPage
{
    public JuzListPage(JuzListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnJuzTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not Grid grid || grid.BindingContext is not JuzItem item)
            return;

        await Shell.Current.GoToAsync($"{Routes.MushafPage}?pageNumber={item.StartPage}");
    }
}