using Microsoft.Extensions.Logging;
using DandasTools.Core.Services;
using DandasTools.Core.Interfaces;
using DandasTools.Infrastructure.Repository;
using MudBlazor.Services;


namespace DandasTools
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
                });

            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddMudServices();
            builder.Services.AddSingleton<DatabaseState>();
            builder.Services.AddScoped<IKnudeRepository, KnudeRepository>();
            builder.Services.AddScoped<KnudeService>();
            builder.Services.AddScoped<IXmlImportService, XmlImportService>();


#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
