using AntonioArgos.Data;
using AntonioArgos.Services;
using AntonioArgos.ViewModels;
using Microsoft.Extensions.Logging;
using AntonioArgos.Views;





namespace AntonioArgos
{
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

#if DEBUG
    		builder.Logging.AddDebug();
            builder.Services.AddSingleton<ArgosDatabase>();
            builder.Services.AddSingleton<AsteroidService>();
            builder.Services.AddSingleton<FavoriteService>();
            builder.Services.AddTransient<FavoritesViewModel>();
            builder.Services.AddTransient<FavoritesPage>();






#endif

            return builder.Build();
        }
    }
}
