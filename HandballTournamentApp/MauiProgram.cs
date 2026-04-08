//vyuzitie AI pri vytvarani tejto triedy
using HandballTournamentApp.Data;
using HandballTournamentApp.Models;
using HandballTournamentApp.Service;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Storage;
using SQLite;

namespace HandballTournamentApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder.UseMauiApp<App>()
               .ConfigureFonts(fonts =>
               {
                   fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                   fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
               });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        /* ------------------------------------------------
         * 1. Jediná (singleton) SQLiteAsyncConnection
         * ------------------------------------------------ */
        builder.Services.AddSingleton<SQLiteAsyncConnection>(sp =>
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, "handball.sqlite");
            var conn = new SQLiteAsyncConnection(path);

            // tabulky – stačí raz, ak existujú, nič sa nedeje
            conn.CreateTableAsync<Team>().Wait();
            conn.CreateTableAsync<Player>().Wait();
            conn.CreateTableAsync<Match>().Wait();
            conn.CreateTableAsync<Tournament>().Wait();
            return conn;
        });

        /* ------------------------------------------------
         * 2. Repozitáre
         * ------------------------------------------------ */
        builder.Services.AddSingleton<ITeamRepository, TeamRepository>();
        builder.Services.AddSingleton<IPlayerRepository, PlayerRepository>();
        builder.Services.AddSingleton<IMatchRepository, MatchRepository>();
        builder.Services.AddSingleton<ITournamentRepository, TournamentRepository>();

        /* ------------------------------------------------
         * 3. Business-services
         * ------------------------------------------------ */
        builder.Services.AddSingleton<ITeamService, TeamService>();
        builder.Services.AddSingleton<IPlayerService, PlayerService>();
        builder.Services.AddSingleton<IMatchService, MatchService>();
        builder.Services.AddSingleton<ITournamentService, TournamentService>();

        // Register pages for navigation
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<AppShell>();

        return builder.Build();
    }
}