using MushafApp.Helpers;

namespace MushafApp.Views.Pages;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private async void OnQuranTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(Routes.QuranPage);
    }

    private async void OnPrayerTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("قريبًا", "صفحة الصلاة ستتم إضافتها لاحقًا", "حسنًا");
    }

    private async void OnAdhanTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("قريبًا", "صفحة الأذان ستتم إضافتها لاحقًا", "حسنًا");
    }

    private async void OnAzkarTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("قريبًا", "صفحة الأذكار ستتم إضافتها لاحقًا", "حسنًا");
    }

    private async void OnRamadanTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("قريبًا", "صفحة رمضان ستتم إضافتها لاحقًا", "حسنًا");
    }

    private async void OnQiblaTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("قريبًا", "صفحة القبلة ستتم إضافتها لاحقًا", "حسنًا");
    }

    private async void OnKhatmaTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("قريبًا", "صفحة الختمة ستتم إضافتها لاحقًا", "حسنًا");
    }

    private async void OnWidgetsTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("قريبًا", "صفحة الودجات ستتم إضافتها لاحقًا", "حسنًا");
    }

    private async void OnSettingsTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("قريبًا", "صفحة الثيمات ستتم إضافتها لاحقًا", "حسنًا");
    }
}