using MushafApp.Helpers;
using MushafApp.Models;
using MushafApp.ViewModels;

namespace MushafApp.Views.Pages;

public partial class RubListPage : ContentPage
{
    private readonly RubListViewModel _viewModel;

    public RubListPage(RubListViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }

    private async void OnRubTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not RubItem item)
            return;

        await Shell.Current.GoToAsync($"{Routes.MushafPage}?pageNumber={item.StartPage}");
    }
}