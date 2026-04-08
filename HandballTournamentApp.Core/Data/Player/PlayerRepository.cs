using HandballTournamentApp.Models;
using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HandballTournamentApp.Data;

/// <summary>
/// SQLite implementácia IPlayerRepository pre prácu s údajmi hráčov v databáze.
/// </summary>
public class PlayerRepository : IPlayerRepository
{
    private readonly SQLiteAsyncConnection _db;

    /// <summary>
    /// Inicializuje novú inštanciu triedy <see cref="PlayerRepository"/>.
    /// </summary>
    /// <param name="db">SQLite spojenie na prístup k databáze.</param>
    public PlayerRepository(SQLiteAsyncConnection db)
    {
        _db = db;
        _db.CreateTableAsync<Player>().Wait();   // istota, že tabuľka existuje
    }

    /// <summary>
    /// Vráti všetkých hráčov v databáze.
    /// </summary>
    /// <returns>Zoznam všetkých hráčov.</returns>
    public Task<List<Player>> GetAllAsync() =>
        _db.Table<Player>().ToListAsync();

    /// <summary>
    /// Vráti hráčov priradených konkrétnemu tímu.
    /// </summary>
    /// <param name="teamId">Identifikátor tímu.</param>
    /// <returns>Zoznam hráčov patriacich k danému tímu.</returns>
    public Task<List<Player>> GetByTeamAsync(int teamId) =>
        _db.Table<Player>()
           .Where(p => p.TeamId == teamId)
           .ToListAsync();

    /// <summary>
    /// Nájde hráča podľa Id alebo vráti null.
    /// </summary>
    /// <param name="id">Identifikátor hráča.</param>
    /// <returns>Hráč s daným identifikátorom alebo null, ak hráč neexistuje.</returns>
    public Task<Player?> GetByIdAsync(int id) =>
        _db.FindAsync<Player?>(id);

    /// <summary>
    /// Uloží alebo aktualizuje hráča v databáze.
    /// </summary>
    /// <param name="player">Hráč, ktorý sa má uložiť alebo aktualizovať.</param>
    /// <returns>Počet ovplyvnených riadkov v databáze.</returns>
    public Task<int> SaveAsync(Player player) =>
        player.Id == 0
            ? _db.InsertAsync(player)     
            : _db.UpdateAsync(player);    

    /// <summary>
    /// Vymaže hráča z databázy.
    /// </summary>
    /// <param name="player">Hráč, ktorý sa má vymazať.</param>
    /// <returns>Počet vymazaných riadkov v databáze.</returns>
    public Task<int> DeleteAsync(Player player) =>
        _db.DeleteAsync<Player>(player);
}