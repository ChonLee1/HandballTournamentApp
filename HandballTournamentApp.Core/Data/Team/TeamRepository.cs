using HandballTournamentApp.Models;
using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;


namespace HandballTournamentApp.Data;

/// <summary>
/// Repozitár pre prácu s tímami. Zabezpečuje perzistenciu tímov v SQLite databáze.
/// </summary>
public class TeamRepository : ITeamRepository
{
    private readonly SQLiteAsyncConnection _db;

    /// <summary>
    /// Inicializuje novú inštanciu triedy <see cref="TeamRepository"/>.
    /// </summary>
    /// <param name="db">SQLite spojenie na prístup k databáze.</param>
    public TeamRepository(SQLiteAsyncConnection db)
    {
        _db = db;
        // istota, že tabuľka existuje
        _ = _db.CreateTableAsync<Team>();
    }

    /// <summary>
    /// Vráti všetky tímy; bez hráčov (hráčov načítaš samostatne).
    /// </summary>
    /// <returns>Zoznam všetkých tímov.</returns>
    public Task<List<Team>> GetAllAsync() =>
        _db.Table<Team>().ToListAsync();

    /// <summary>
    /// Nájde tím podľa Id.
    /// </summary>
    /// <param name="id">Identifikátor tímu.</param>
    /// <returns>Tím s daným identifikátorom alebo null, ak tím neexistuje.</returns>
    public Task<Team?> GetByIdAsync(int id) =>
        _db.FindAsync<Team?>(id);

    /// <summary>
    /// Uloží (insert alebo update) entitu.
    /// </summary>
    /// <param name="team">Tím, ktorý sa má uložiť alebo aktualizovať.</param>
    /// <returns>Počet ovplyvnených riadkov v databáze.</returns>
    public Task<int> SaveAsync(Team team) =>
        team.Id == 0
            ? _db.InsertAsync(team)
            : _db.UpdateAsync(team);

    /// <summary>
    /// Odstráni tím podľa Id.
    /// </summary>
    /// <param name="id">Identifikátor tímu, ktorý sa má vymazať.</param>
    /// <returns>Počet vymazaných riadkov v databáze.</returns>
    public Task<int> DeleteAsync(int id) =>
        _db.DeleteAsync<Team>(id);

    /// <summary>
    /// Načíta tím vrátane zoznamu jeho hráčov.
    /// </summary>
    /// <param name="id">Identifikátor tímu.</param>
    /// <returns>Tím vrátane zoznamu hráčov alebo null, ak tím neexistuje.</returns>
    public async Task<Team?> GetWithPlayersAsync(int id)
    {
        var team = await _db.FindAsync<Team>(id);
        if (team is null) return null;

        var players = await _db.Table<Player>()
                               .Where(p => p.TeamId == id)
                               .ToListAsync();
        team.Players = players;
        return team;
    }
}