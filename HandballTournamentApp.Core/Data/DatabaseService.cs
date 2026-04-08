
using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using HandballTournamentApp.Models;

namespace HandballTournamentApp.Data
{
    /// <summary>
    /// Centrálna trieda, ktorá spravuje SQLiteAsyncConnection
    /// a poskytuje generické CRUD pre všetky entity.
    /// </summary>
    public sealed class DatabaseService : IAsyncDisposable
    {
        /// <summary>
        /// SQLite spojenie na prístup k databáze, ktoré môžu využívať konkrétne repozitáre.
        /// </summary>
        public SQLiteAsyncConnection Connection { get; }

        /// <summary>
        /// Inicializuje novú inštanciu triedy <see cref="DatabaseService"/> s danou cestou k databáze.
        /// </summary>
        /// <param name="dbPath">Cesta k databázovému súboru. Ak nie je zadaná, použije sa predvolená cesta v lokálnom adresári aplikácie.</param>
        public DatabaseService(string? dbPath = null)
        {
            if (string.IsNullOrWhiteSpace(dbPath))
            {
                var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                dbPath = Path.Combine(folder, "handball.db");
            }

            Connection = new SQLiteAsyncConnection(dbPath);

            // Založ všetky tabuľky naraz
            Connection.CreateTableAsync<Team>().Wait();
            Connection.CreateTableAsync<Player>().Wait();
            Connection.CreateTableAsync<Match>().Wait();
            Connection.CreateTableAsync<Tournament>().Wait();
            Connection.CreateTableAsync<TournamentTeam>().Wait();
        }

        // ----------- Generické CRUD metódy ------------
        //Tento template pristup navrholo AI

        /// <summary>
        /// Vráti všetky záznamy daného typu (table).
        /// </summary>
        /// <typeparam name="T">Typ entity, ktorá reprezentuje databázovú tabuľku.</typeparam>
        /// <returns>Zoznam všetkých záznamov daného typu.</returns>
        public Task<List<T>> GetAllAsync<T>() where T : new()
            => Connection.Table<T>().ToListAsync();

        /// <summary>
        /// Vráti záznam podľa primárneho kľúča (Id).
        /// </summary>
        /// <typeparam name="T">Typ entity, ktorá reprezentuje databázovú tabuľku.</typeparam>
        /// <param name="id">Identifikátor záznamu.</param>
        /// <returns>Záznam s daným identifikátorom.</returns>
        public Task<T> GetByIdAsync<T>(int id) where T : new()
            => Connection.FindAsync<T>(id);

        /// <summary>
        /// Vloží nový záznam alebo aktualizuje existujúci podľa Id.
        /// </summary>
        /// <typeparam name="T">Typ entity, ktorá reprezentuje databázovú tabuľku.</typeparam>
        /// <param name="item">Entita, ktorá sa má vložiť alebo aktualizovať.</param>
        /// <returns>Počet ovplyvnených riadkov v databáze.</returns>
        /// <exception cref="InvalidOperationException">Vyhodená, ak typ T nemá vlastnosť Id.</exception>
        public Task<int> InsertOrUpdateAsync<T>(T item) where T : new()
        {
            // predpokladáme, že každá entita má vlastnosť "Id"
            var pi = typeof(T).GetProperty("Id");
            if (pi == null)
                throw new InvalidOperationException($"Type {typeof(T)} has no Id property");

            var id = (int)pi.GetValue(item)!;
            return id == 0
                ? Connection.InsertAsync(item)
                : Connection.UpdateAsync(item);
        }

        /// <summary>
        /// Odstráni záznam daného typu podľa Id.
        /// </summary>
        /// <typeparam name="T">Typ entity, ktorá reprezentuje databázovú tabuľku.</typeparam>
        /// <param name="id">Identifikátor záznamu, ktorý sa má odstrániť.</param>
        /// <returns>Počet vymazaných riadkov v databáze.</returns>
        public Task<int> DeleteByIdAsync<T>(int id) where T : new()
            => Connection.DeleteAsync<T>(id);

        /// <summary>
        /// Odstráni záznam (dá sa použiť, ak máš instanciu).
        /// </summary>
        /// <typeparam name="T">Typ entity, ktorá reprezentuje databázovú tabuľku.</typeparam>
        /// <param name="item">Entita, ktorá sa má odstrániť.</param>
        /// <returns>Počet vymazaných riadkov v databáze.</returns>
        public Task<int> DeleteAsync<T>(T item) where T : new()
            => Connection.DeleteAsync(item);

        // ----------- Voliteľné rozšírenia ------------

        /// <summary>
        /// Spustí viacero operácií v rámci transakcie.
        /// </summary>
        /// <param name="work">Funkcia, ktorá sa má vykonať v rámci transakcie.</param>
        /// <returns>Task reprezentujúci asynchrónnu operáciu.</returns>
        public async Task RunInTransactionAsync(Func<SQLiteConnection, Task> work)
            => await Connection.RunInTransactionAsync(async conn => await work(conn));

        /// <summary>
        /// Asynchrónne uvoľní prostriedky a zatvorí databázové spojenie.
        /// </summary>
        /// <returns>ValueTask reprezentujúci asynchrónnu operáciu ukončenia.</returns>
        public ValueTask DisposeAsync() => new ValueTask(Connection.CloseAsync());
    }
}