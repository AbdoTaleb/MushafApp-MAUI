using CommunityToolkit.Maui.Behaviors;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics.Platform;
using Microsoft.Maui.Layouts;
using MushafApp.Helpers;
using MushafApp.Models;
using MushafApp.Services;
using MushafApp.ViewModels;

namespace MushafApp.Views.Pages;

public partial class MushafPage : ContentPage, IQueryAttributable
{
    private readonly MushafImagePageService _mushafImagePageService;
    private readonly AyahOverlayService _overlayService;
    private readonly MushafPageBuilderService _mushafPageBuilderService;
    private readonly MushafViewModel _viewModel;

    private bool _lastMiniPlayerVisibleState;
    private bool _isMiniPlayerAnimating;

    private string? _selectedAyahKey;
    private readonly Dictionary<string, List<Border>> _ayahHighlights = new();

    private bool _isTopBarVisible;
    private bool _isLongPressHandled;
    private int _currentPageNumber = 4;

    private int? _requestedSurahNumber;
    private int? _requestedPageNumber;
    private bool _isInitialized;

    private double _originalImageWidth;
    private double _originalImageHeight;

    public MushafPage(
        MushafImagePageService mushafImagePageService,
        AyahOverlayService overlayService,
        MushafPageBuilderService mushafPageBuilderService,
        MushafViewModel viewModel)
    {
        InitializeComponent();

        _mushafImagePageService = mushafImagePageService;
        _overlayService = overlayService;
        _mushafPageBuilderService = mushafPageBuilderService;
        _viewModel = viewModel;

        BindingContext = _viewModel;
    }

    private async void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MushafViewModel.IsMiniPlayerVisible))
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await UpdateMiniPlayerVisibilityAsync(_viewModel.IsMiniPlayerVisible);
            });
        }

        if (e.PropertyName == nameof(MushafViewModel.IsPlaybackActive))
        {
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                UpdatePlayPauseIcon();
            });
        }
        if (e.PropertyName == nameof(MushafViewModel.PlaybackMode))
        {
            MainThread.BeginInvokeOnMainThread(UpdatePlaybackModeIcon);
        }
    }

    private async Task UpdateMiniPlayerVisibilityAsync(bool shouldShow)
    {
        if (_isMiniPlayerAnimating || _lastMiniPlayerVisibleState == shouldShow)
            return;

        _isMiniPlayerAnimating = true;

        try
        {
            if (shouldShow)
            {
                MiniPlayerContainer.IsVisible = true;
                MiniPlayerContainer.Opacity = 0;
                MiniPlayerContainer.TranslationY = 140;

                await Task.WhenAll(
                    MiniPlayerContainer.FadeTo(1, 220, Easing.CubicOut),
                    MiniPlayerContainer.TranslateTo(0, 0, 260, Easing.CubicOut));
            }
            else
            {
                await Task.WhenAll(
                    MiniPlayerContainer.FadeTo(0, 180, Easing.CubicIn),
                    MiniPlayerContainer.TranslateTo(0, 140, 220, Easing.CubicIn));

                MiniPlayerContainer.IsVisible = false;
            }

            _lastMiniPlayerVisibleState = shouldShow;
        }
        finally
        {
            _isMiniPlayerAnimating = false;
        }
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("surahNumber", out var surahValue) &&
            int.TryParse(surahValue?.ToString(), out int surahNumber))
        {
            _requestedSurahNumber = surahNumber;
        }

        if (query.TryGetValue("pageNumber", out var pageValue) &&
            int.TryParse(pageValue?.ToString(), out int pageNumber))
        {
            _requestedPageNumber = pageNumber;
        }

        _isInitialized = false;
    }
    private void OnMiniPlayerCloseClicked(object? sender, EventArgs e)
    {
        _viewModel.StopPlayback();
        UpdatePlayPauseIcon();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        UpdatePlaybackModeIcon();

        string savedFile = Preferences.Get("selected_reciter", "");
        string savedName = Preferences.Get("selected_reciter_name", "");

        if (!string.IsNullOrEmpty(savedFile))
        {
            var service = Handler?.MauiContext?.Services.GetService<AyahSegmentsService>();
            service?.SetReciter(savedFile);

            _viewModel.CurrentReciterName = string.IsNullOrEmpty(savedName)
                ? "القارئ"
                : savedName;
        }

        string mode = Preferences.Get("playback_mode", "continue");

        _viewModel.PlaybackMode = mode switch
        {
            "repeat" => PlaybackMode.Repeat,
            "stop" => PlaybackMode.Stop,
            _ => PlaybackMode.Continue
        };

        _viewModel.PropertyChanged -= ViewModel_PropertyChanged;
        _viewModel.PropertyChanged += ViewModel_PropertyChanged;

        if (_isInitialized)
            return;

        if (_requestedPageNumber.HasValue)
        {
            _currentPageNumber = _requestedPageNumber.Value;
        }
        else if (_requestedSurahNumber.HasValue)
        {
            _currentPageNumber = await _mushafPageBuilderService
                .GetFirstPageForSurahAsync(_requestedSurahNumber.Value);
        }

        _isInitialized = true;
        await LoadCurrentPageAsync();
        UpdatePlayPauseIcon();

        _lastMiniPlayerVisibleState = !_viewModel.IsMiniPlayerVisible;
        await UpdateMiniPlayerVisibilityAsync(_viewModel.IsMiniPlayerVisible);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.StopPlayback();
        _viewModel.PropertyChanged -= ViewModel_PropertyChanged;
    }

    private void OnPlaybackModeClicked(object? sender, EventArgs e)
    {
        _viewModel.PlaybackMode = _viewModel.PlaybackMode switch
        {
            PlaybackMode.Continue => PlaybackMode.Repeat,
            PlaybackMode.Repeat => PlaybackMode.Stop,
            PlaybackMode.Stop => PlaybackMode.Continue,
            _ => PlaybackMode.Continue
        };

        // حفظ
        Preferences.Set("playback_mode", _viewModel.PlaybackMode.ToString().ToLower());

        UpdatePlaybackModeIcon();
    }


    private void UpdatePlaybackModeIcon()
    {
        if (PlaybackModeButton == null)
            return;

        PlaybackModeButton.Source = _viewModel.PlaybackMode switch
        {
            PlaybackMode.Continue => "Player/mode_continue.png",
            PlaybackMode.Repeat => "Player/repeat.png",
            PlaybackMode.Stop => "Player/stop_mode.png",
            _ => "Player/mode_continue.png"
        };
    }

    private async void OnMainMenuTapped(object? sender, TappedEventArgs e)
    {
        string action = await DisplayActionSheet(
            "القائمة الرئيسية",
            "إلغاء",
            null,
            "الصفحة الرئيسية",
            "قائمة السور",
            "الأجزاء",
            "الأحزاب",
            "الإعدادات");

        switch (action)
        {
            case "الصفحة الرئيسية":
                await Shell.Current.GoToAsync($"//{Routes.HomePage}");
                break;

            case "قائمة السور":
                await Shell.Current.GoToAsync(Routes.SurahListPage);
                break;

            case "الأجزاء":
                await Shell.Current.GoToAsync(Routes.JuzListPage);
                break;

            case "الأحزاب":
                await Shell.Current.GoToAsync(Routes.HizbListPage);
                break;

            case "الإعدادات":
                await Shell.Current.GoToAsync(Routes.SettingsPage);
                break;
        }
    }

    private static readonly List<ReciterItem> AvailableReciters = new()
{
    new()
    {
        DisplayName = "عبدالباسط",
        FileName = "ayah-recitation-abdul-basit-abdul-samad-murattal-hafs-950.json"
    },
    new()
    {
        DisplayName = "السديس",
        FileName = "ayah-recitation-abdul-rahman-al-sudais-murattal-hafs-951.json"
    },
    new()
    {
        DisplayName = "الحصري",
        FileName = "ayah-recitation-mahmoud-khalil-al-husary-murattal-hafs-955.json"
    },
    new()
    {
        DisplayName = "العفاسي",
        FileName = "ayah-recitation-mishari-rashid-al-afasy-murattal-hafs-953.json"
    },
    new()
    {
        DisplayName = "المنشاوي",
        FileName = "ayah-recitation-muhammad-siddiq-al-minshawi-murattal-hafs-959.json"
    }
};
    private async void OnMiniPlayerSettingsClicked(object? sender, EventArgs e)
    {
        string action = await DisplayActionSheet(
            "الإعدادات",
            "إلغاء",
            null,
            "القارئ",
            "استمرار تلقائي",
            "تكرار الآية",
            "إيقاف بعد الآية");

        if (action == "إلغاء")
            return;

        switch (action)
        {
            case "استمرار تلقائي":
                _viewModel.PlaybackMode = PlaybackMode.Continue;
                Preferences.Set("playback_mode", "continue");
                UpdatePlaybackModeIcon();
                return;

            case "تكرار الآية":
                _viewModel.PlaybackMode = PlaybackMode.Repeat;
                Preferences.Set("playback_mode", "repeat");
                UpdatePlaybackModeIcon();
                return;

            case "إيقاف بعد الآية":
                _viewModel.PlaybackMode = PlaybackMode.Stop;
                Preferences.Set("playback_mode", "stop");
                UpdatePlaybackModeIcon();
                return;

            case "القارئ":
                await ShowReciterSelectionAsync();
                return;
        }
    }


    private async Task LoadCurrentPageAsync()
    {
        await LoadPageImageAsync(_currentPageNumber);

        await Task.Delay(120);

        LayoutPageManually();
        UpdatePageTitle();

        await _viewModel.LoadPageAsync(_currentPageNumber);
        await LoadOverlayAsync(_currentPageNumber);
        UpdatePlayPauseIcon();
    }

    private async Task LoadOverlayAsync(int pageNumber)
    {
        try
        {
            OverlayLayer.Children.Clear();
            _ayahHighlights.Clear();
            _selectedAyahKey = null;

            var data = await _overlayService.LoadPageOverlayAsync(pageNumber);

            if (data == null || data.Ayahs == null || data.Ayahs.Count == 0)
                return;

            foreach (var ayah in data.Ayahs)
            {
                string ayahKey = $"{ayah.Surah}:{ayah.Ayah}";
                var borders = new List<Border>();

                foreach (var box in ayah.Boxes)
                {
                    double x = box.X * OverlayLayer.Width;
                    double y = box.Y * OverlayLayer.Height;
                    double width = box.Width * OverlayLayer.Width;
                    double height = box.Height * OverlayLayer.Height;

                    var highlight = new Border
                    {
                        BackgroundColor = Colors.Transparent,
                        Stroke = Colors.Transparent,
                        StrokeThickness = 0,
                        InputTransparent = true,
                        StrokeShape = new RoundRectangle
                        {
                            CornerRadius = new CornerRadius(8)
                        }
                    };

                    AbsoluteLayout.SetLayoutBounds(highlight, new Rect(x, y, width, height));
                    AbsoluteLayout.SetLayoutFlags(highlight, AbsoluteLayoutFlags.None);

                    OverlayLayer.Children.Add(highlight);
                    borders.Add(highlight);

                    var touchArea = new Border
                    {
                        BackgroundColor = Colors.Transparent,
                        Stroke = Colors.Transparent,
                        StrokeThickness = 0
                    };

                    var tap = new TapGestureRecognizer();
                    tap.Tapped += async (_, _) =>
                    {
                        if (_isLongPressHandled)
                        {
                            _isLongPressHandled = false;
                            return;
                        }

                        await ToggleTopBarAsync();
                    };
                    touchArea.GestureRecognizers.Add(tap);

                    var longPressBehavior = new TouchBehavior
                    {
                        LongPressDuration = 500,
                        PressedOpacity = 1
                    };

                    longPressBehavior.LongPressCommand = new Command(async () =>
                    {
                        _isLongPressHandled = true;
                        await OnAyahLongPressedAsync(ayah.Surah, ayah.Ayah);
                    });

                    touchArea.Behaviors.Add(longPressBehavior);

                    AbsoluteLayout.SetLayoutBounds(touchArea, new Rect(x, y, width, height));
                    AbsoluteLayout.SetLayoutFlags(touchArea, AbsoluteLayoutFlags.None);

                    OverlayLayer.Children.Add(touchArea);
                }

                _ayahHighlights[ayahKey] = borders;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Overlay Error", ex.Message, "OK");
        }
    }

    private async Task OnAyahLongPressedAsync(int surahNumber, int ayahNumber)
    {
        await SelectAyahAsync(surahNumber, ayahNumber);

        string action = await DisplayActionSheet(
            $"الآية {ayahNumber}",
            "إلغاء",
            null,
            "نسخ",
            "استماع",
            "تفسير");

        switch (action)
        {
            case "نسخ":
                await CopyAyahAsync(surahNumber, ayahNumber);
                return;

            case "استماع":
                await ListenToAyahAsync(surahNumber, ayahNumber);
                return;

            case "تفسير":
                await ShowTafsirAsync(surahNumber, ayahNumber);
                return;

            case "إلغاء":
                ClearSelectedAyah();
                return;
        }
    }

    private async Task SelectAyahAsync(int surahNumber, int ayahNumber)
    {
        ClearSelectedAyah();

        string ayahKey = $"{surahNumber}:{ayahNumber}";

        if (_ayahHighlights.TryGetValue(ayahKey, out var newBorders))
        {
            foreach (var border in newBorders)
            {
                border.BackgroundColor = Color.FromRgba(255, 215, 0, 90);
                border.Stroke = Colors.OrangeRed;
                border.StrokeThickness = 2;
            }

            _selectedAyahKey = ayahKey;
        }

        await Task.CompletedTask;
    }

    private async Task CopyAyahAsync(int surahNumber, int ayahNumber)
    {
        try
        {
            string ayahText = await _mushafPageBuilderService.GetAyahTextAsync(surahNumber, ayahNumber);

            if (string.IsNullOrWhiteSpace(ayahText))
            {
                ClearSelectedAyah();
                await DisplayAlert("تنبيه", "لم يتم العثور على نص الآية.", "OK");
                return;
            }

            await Clipboard.Default.SetTextAsync(ayahText);

            ClearSelectedAyah();

            await Task.Delay(50);
            await MainThread.InvokeOnMainThreadAsync(() => { });

            await DisplayAlert("تم", "تم نسخ الآية", "OK");
        }
        catch (Exception ex)
        {
            ClearSelectedAyah();
            await DisplayAlert("خطأ", ex.Message, "OK");
        }
    }

    private async Task ListenToAyahAsync(int surahNumber, int ayahNumber)
    {
        try
        {
            await _viewModel.PlayAyahAsync(surahNumber, ayahNumber);
            UpdatePlayPauseIcon();
        }
        catch (Exception ex)
        {
            await DisplayAlert("خطأ", ex.Message, "OK");
        }
    }

    private async Task ShowTafsirAsync(int surahNumber, int ayahNumber)
    {
        await DisplayAlert("تفسير", $"عرض تفسير الآية {ayahNumber} من سورة {surahNumber}", "OK");
    }

    private void UpdatePageTitle()
    {
        TitleLabel.Text = $"المصحف - الصفحة {_currentPageNumber}";
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        if (_originalImageWidth > 0 && _originalImageHeight > 0)
        {
            LayoutPageManually();
        }
    }

    private async Task LoadPageImageAsync(int pageNumber)
    {
        try
        {
            string fileName = _mushafImagePageService.GetPageImageFileName(pageNumber);

            using Stream stream = await FileSystem.OpenAppPackageFileAsync(fileName);
            using MemoryStream memoryStream = new();
            await stream.CopyToAsync(memoryStream);

            byte[] imageBytes = memoryStream.ToArray();

            var imageSource = ImageSource.FromStream(() => new MemoryStream(imageBytes));
            PageImage.Source = imageSource;

            var image = PlatformImage.FromStream(new MemoryStream(imageBytes));
            _originalImageWidth = image.Width;
            _originalImageHeight = image.Height;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private void LayoutPageManually()
    {
        if (RootLayout.Width <= 0 || RootLayout.Height <= 0)
            return;

        double availableWidth = RootLayout.Width;
        double availableHeight = RootLayout.Height;

        // Keep mushaf aspect ratio close to your source pages
        double aspectRatio = 400.0 / 838.0;

        double pageWidth = availableWidth * 0.96;
        double pageHeight = pageWidth / aspectRatio;

        // If height is too large, fit by height instead
        if (pageHeight > availableHeight)
        {
            pageHeight = availableHeight;
            pageWidth = pageHeight * aspectRatio;
        }

        double x = (availableWidth - pageWidth) / 2;
        double y = 0;

        AbsoluteLayout.SetLayoutBounds(PageImage, new Rect(x, y, pageWidth, pageHeight));
        AbsoluteLayout.SetLayoutFlags(PageImage, AbsoluteLayoutFlags.None);

        AbsoluteLayout.SetLayoutBounds(OverlayLayer, new Rect(x, y, pageWidth, pageHeight));
        AbsoluteLayout.SetLayoutFlags(OverlayLayer, AbsoluteLayoutFlags.None);
    }

    private async void OnScreenTapped(object? sender, TappedEventArgs e)
    {
        if (_isLongPressHandled)
        {
            _isLongPressHandled = false;
            return;
        }

        await ToggleTopBarAsync();
    }

    private async Task ToggleTopBarAsync()
    {
        if (_isTopBarVisible)
        {
            await HideTopBarAsync();
        }
        else
        {
            await ShowTopBarAsync();
        }
    }

    private async Task ShowTopBarAsync()
    {
        TopBar.IsVisible = true;
        BottomBar.IsVisible = true;

        await Task.WhenAll(
            TopBar.FadeTo(1, 180),
            BottomBar.FadeTo(1, 180));

        _isTopBarVisible = true;
    }

    private async Task HideTopBarAsync()
    {
        await Task.WhenAll(
            TopBar.FadeTo(0, 180),
            BottomBar.FadeTo(0, 180));

        TopBar.IsVisible = false;
        BottomBar.IsVisible = false;

        _isTopBarVisible = false;
    }

    private async void OnPreviousPageClicked(object? sender, EventArgs e)
    {
        if (_currentPageNumber <= 1)
            return;

        _viewModel.StopPlayback();

        _currentPageNumber--;
        await LoadCurrentPageAsync();
    }

    private async void OnNextPageClicked(object? sender, EventArgs e)
    {
        if (_currentPageNumber >= 604)
            return;

        _viewModel.StopPlayback();

        _currentPageNumber++;
        await LoadCurrentPageAsync();
    }



    private async Task ShowReciterSelectionAsync()
    {
        string[] reciterNames = AvailableReciters
            .Select(r => r.DisplayName)
            .ToArray();

        string reciterAction = await DisplayActionSheet(
            "اختر القارئ",
            "إلغاء",
            null,
            reciterNames);

        if (reciterAction == "إلغاء")
            return;

        var selectedReciter = AvailableReciters
            .FirstOrDefault(r => r.DisplayName == reciterAction);

        if (selectedReciter is null)
            return;

        var service = Handler?.MauiContext?.Services.GetService<AyahSegmentsService>();
        service?.SetReciter(selectedReciter.FileName);

        Preferences.Set("selected_reciter", selectedReciter.FileName);
        Preferences.Set("selected_reciter_name", selectedReciter.DisplayName);

        _viewModel.CurrentReciterName = selectedReciter.DisplayName;

        await DisplayAlert("تم", $"تم اختيار القارئ: {selectedReciter.DisplayName}", "حسنًا");
    }

    private async void OnBackTapped(object? sender, TappedEventArgs e)
    {
        _viewModel.StopPlayback();
        await Shell.Current.GoToAsync("..");
    }

    private void ClearSelectedAyah()
    {
        if (string.IsNullOrEmpty(_selectedAyahKey))
            return;

        if (_ayahHighlights.TryGetValue(_selectedAyahKey, out var borders))
        {
            foreach (var border in borders)
            {
                border.BackgroundColor = Colors.Transparent;
                border.Stroke = Colors.Transparent;
                border.StrokeThickness = 0;
            }
        }

        _selectedAyahKey = null;
    }

    private async void OnMiniPlayerPreviousClicked(object? sender, EventArgs e)
    {
        await _viewModel.PlayPreviousFromMiniPlayerAsync();
        UpdatePlayPauseIcon();
    }

    private async void OnMiniPlayerPlayPauseClicked(object? sender, EventArgs e)
    {
        await _viewModel.TogglePlayPauseAsync();
        UpdatePlayPauseIcon();
    }

    private async void OnMiniPlayerNextClicked(object? sender, EventArgs e)
    {
        await _viewModel.PlayNextFromMiniPlayerAsync();
        UpdatePlayPauseIcon();
    }

    private void OnMiniPlayerStopClicked(object? sender, EventArgs e)
    {
        _viewModel.StopPlayback();
        UpdatePlayPauseIcon();
    }

   

    private void UpdatePlayPauseIcon()
    {
        if (PlayPauseButton is null)
            return;

        PlayPauseButton.Source = _viewModel.IsPlaybackActive
            ? "Player/pause.png"
            : "Player/play.png";
    }
}