using HandballTournamentApp.Models;
using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HandballTournamentApp.Data;

/// <summary>
/// Repozitár pre prácu so zápasmi. Zabezpečuje perzistenciu zápasov v SQLite databáze.
/// </summary>
public class MatchRepository : IMatchRepository
{
    private readonly SQLiteAsyncConnection _db;

    /// <summary>
    /// Inicializuje novú inštanciu triedy <see cref="MatchRepository"/>.
    /// </summary>
    /// <param name="db">SQLite spojenie na prístup k databáze.</param>
    public MatchRepository(SQLiteAsyncConnection db)
    {
        _db = db;
        _db.CreateTableAsync<Match>().Wait();
    }

    /// <summary>
    /// Získa zápas podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor zápasu.</param>
    /// <returns>Zápas s daným identifikátorom alebo null, ak zápas neexistuje.</returns>
    public Task<Match?> GetByIdAsync(int id)
    {
        return _db.FindAsync<Match?>(id);
    }

    /// <summary>
    /// Získa všetky zápasy patriace k danému turnaju.
    /// </summary>
    /// <param name="tid">Identifikátor turnaja.</param>
    /// <returns>Zoznam zápasov pre daný turnaj.</returns>
    public Task<List<Match>> GetByTournamentAsync(int tid)
    {
        return _db.Table<Match>().Where(m => m.TournamentId == tid).ToListAsync();
    }

    /// <summary>
    /// Uloží alebo aktualizuje zápas v databáze.
    /// </summary>
    /// <param name="match">Zápas, ktorý sa má uložiť alebo aktualizovať.</param>
    /// <returns>Počet ovplyvnených riadkov v databáze.</returns>
    public Task<int> SaveAsync(Match match)
    {
        return match.Id == 0 ? _db.InsertAsync(match) : _db.UpdateAsync(match);
    }

    /// <summary>
    /// Vymaže zápas z databázy podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor zápasu, ktorý sa má vymazať.</param>
    /// <returns>Počet vymazaných riadkov v databáze.</returns>
    public Task<int> DeleteAsync(int id)
    {
        return _db.DeleteAsync<Match>(id);
    }
}