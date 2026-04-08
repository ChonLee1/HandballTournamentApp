using HandballTournamentApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HandballTournamentApp.Data;

/// <summary>
/// Rozhranie pre prístup k údajom tímov v databáze.
/// </summary>
public interface ITeamRepository
{
    /// <summary>
    /// Získa všetky tímy z databázy.
    /// </summary>
    /// <returns>Zoznam všetkých tímov.</returns>
    Task<List<Team>> GetAllAsync();            // SELECT *

    /// <summary>
    /// Získa tím podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor tímu.</param>
    /// <returns>Tím s daným identifikátorom alebo null, ak tím neexistuje.</returns>
    Task<Team?> GetByIdAsync(int id);     // SELECT WHERE Id

    /// <summary>
    /// Uloží alebo aktualizuje tím v databáze.
    /// </summary>
    /// <param name="team">Tím, ktorý sa má uložiť alebo aktualizovať.</param>
    /// <returns>Počet ovplyvnených riadkov v databáze.</returns>
    Task<int> SaveAsync(Team team);     // INSERT alebo UPDATE

    /// <summary>
    /// Vymaže tím z databázy podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor tímu, ktorý sa má vymazať.</param>
    /// <returns>Počet vymazaných riadkov v databáze.</returns>
    Task<int> DeleteAsync(int id);      // DELETE
}