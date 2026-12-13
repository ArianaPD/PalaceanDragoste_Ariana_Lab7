using Microsoft.Extensions.Logging;
using PalaceanDragoste_Ariana_Lab7.Data;

namespace PalaceanDragoste_Ariana_Lab7;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<ShoppingListDatabase>();
        builder.Services.AddSingleton<ListEntryPage>();
        builder.Services.AddTransient<ListPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}