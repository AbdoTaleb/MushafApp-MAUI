using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using MushafApp.Services;
using MushafApp.ViewModels;
using MushafApp.Views.Pages;
using Plugin.Maui.Audio;

namespace MushafApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .AddAudio()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("DigitalKhattV2.otf", "DigitalKhattV2");
                fonts.AddFont("quran-common.ttf", "QuranCommon");
                fonts.AddFont("QCF_SurahHeader_COLOR-Regular.ttf", "SurahHeader");

            });

        builder.Services.AddSingleton<MushafDatabaseService>();
        builder.Services.AddSingleton<SurahMetadataService>();
        builder.Services.AddSingleton<MushafPageBuilderService>();
        builder.Services.AddSingleton<AyahSegmentsService>();
        builder.Services.AddSingleton<AyahAudioService>();

        builder.Services.AddTransient<MushafViewModel>();
        builder.Services.AddTransient<MushafPage>();

        builder.Services.AddSingleton<QuranIndexService>();
        builder.Services.AddTransient<JuzListViewModel>();
        builder.Services.AddTransient<JuzListPage>();
        builder.Services.AddTransient<HizbListViewModel>();
        builder.Services.AddTransient<HizbListPage>();

        builder.Services.AddTransient<RubListViewModel>();
        builder.Services.AddTransient<RubListPage>();
        builder.Services.AddSingleton<MushafImagePageService>();
        builder.Services.AddSingleton<AyahOverlayService>();
#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}