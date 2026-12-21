using GymMobile.Features.Home;

using Microsoft.Extensions.Logging;

namespace GymMobile;

internal static class MauiProgram
{
    internal static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services.AddTransient<HomeViewModel>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
