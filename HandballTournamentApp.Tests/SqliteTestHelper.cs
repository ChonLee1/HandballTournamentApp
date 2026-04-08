using SQLite;
using HandballTournamentApp.Models;

public static class SqliteTestHelper
{
    public static SQLiteAsyncConnection CreateInMemory()
    {
        var path = Path.GetTempFileName();          // dočasný súbor
        var conn = new SQLiteAsyncConnection(path);

        // tabuľky použité v testoch
        conn.CreateTableAsync<Team>().Wait();
        conn.CreateTableAsync<Match>().Wait();
        conn.CreateTableAsync<Player>().Wait();
        conn.CreateTableAsync<Tournament>().Wait();

        conn.ExecuteAsync("DELETE FROM sqlite_sequence").Wait();

        return conn;
    }
}