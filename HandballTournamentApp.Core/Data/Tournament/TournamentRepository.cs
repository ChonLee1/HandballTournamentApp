
using HandballTournamentApp.Models;
using SQLite;

namespace HandballTournamentApp.Data;

/// <summary>
/// Repozitár pre prácu s turnajmi. Zabezpečuje perzistenciu turnajov v SQLite databáze.
/// </summary>
public class TournamentRepository : ITournamentRepository
{
    private readonly SQLiteAsyncConnection _db;

    /// <summary>
    /// Inicializuje novú inštanciu triedy <see cref="TournamentRepository"/>.
    /// </summary>
    /// <param name="db">SQLite spojenie na prístup k databáze.</param>
    public TournamentRepository(SQLiteAsyncConnection db)
    {
        _db = db;
        _db.CreateTableAsync<Tournament>().Wait();
    }

    /// <summary>
    /// Vytvorí nový turnaj v databáze.
    /// </summary>
    /// <param name="tournament">Turnaj, ktorý sa má vytvoriť.</param>
    /// <returns>Počet pridaných riadkov v databáze.</returns>
    public Task<int> CreateAsync(Tournament tournament) =>
        _db.InsertAsync(tournament);

    /// <summary>
    /// Vymaže turnaj z databázy podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor turnaja, ktorý sa má vymazať.</param>
    /// <returns>Počet vymazaných riadkov v databáze.</returns>
    public Task<int> DeleteAsync(int id) =>
        _db.DeleteAsync<Tournament>(id);

    /// <summary>
    /// Získa všetky turnaje z databázy.
    /// </summary>
    /// <returns>Kolekcia všetkých turnajov.</returns>
    public Task<IEnumerable<Tournament>> GetAllAsync() =>
         _db.Table<Tournament>().ToListAsync().ContinueWith(t => (IEnumerable<Tournament>)t.Result);

    /// <summary>
    /// Získa turnaj podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor turnaja.</param>
    /// <returns>Turnaj s daným identifikátorom.</returns>
    public Task<Tournament> GetByIdAsync(int id) =>
        _db.Table<Tournament>().Where(x => x.Id == id).FirstOrDefaultAsync();

    /// <summary>
    /// Aktualizuje existujúci turnaj v databáze.
    /// </summary>
    /// <param name="tournament">Turnaj s aktualizovanými údajmi.</param>
    /// <returns>Počet aktualizovaných riadkov v databáze.</returns>
    public Task<int> UpdateAsync(Tournament tournament) =>
        _db.UpdateAsync(tournament);
}