using GymMobile.Features.Home;

using Microsoft.Extensions.Logging;

namespace GymMobile;

internal static class MauiProgram
{
    internal static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.ConfigureFonts((fc) =>
        {
            fc.AddFont("SpaceGrotesk-Bold.ttf", "SpaceGroteskBold");

            fc.AddFont("Inter_18pt-Regular.ttf", "Inter18ptRegular");
            fc.AddFont("Inter_18pt-Medium.ttf", "Inter18ptMedium");
            fc.AddFont("Inter_18pt-SemiBold.ttf", "Inter18ptSemiBold");
            fc.AddFont("Inter_18pt-Bold.ttf", "Inter18ptBold");
        });

        builder.Services.AddTransient<HomeViewModel>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
