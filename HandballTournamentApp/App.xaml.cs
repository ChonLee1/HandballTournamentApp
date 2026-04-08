using HandballTournamentApp.Data;
using HandballTournamentApp.Views;
using System.Globalization;

namespace HandballTournamentApp;

public partial class App : Application
{
    public static DatabaseService Database { get; private set; }
    public App()
    {
        InitializeComponent();
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "hadzana.db");

        Database = new DatabaseService(dbPath);
        MainPage = new NavigationPage(new HomePage());
    }

}
