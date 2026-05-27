using Microsoft.Extensions.Logging;
using KenpoWorkout.Views;
using KenpoWorkout.ViewModels;
using KenpoWorkout.Services;

namespace KenpoWorkout;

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

        // Services
        builder.Services.AddSingleton<ITechniqueService, TechniqueService>();

        // ViewModels
        builder.Services.AddSingleton<WorkoutViewModel>();
        builder.Services.AddSingleton<TechniquesViewModel>();
        builder.Services.AddTransient<TechniqueDetailViewModel>();

        // Pages
        builder.Services.AddSingleton<WorkoutPage>();
        builder.Services.AddSingleton<TechniquesPage>();
        builder.Services.AddSingleton<AboutPage>();
        builder.Services.AddTransient<TechniqueDetailPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
