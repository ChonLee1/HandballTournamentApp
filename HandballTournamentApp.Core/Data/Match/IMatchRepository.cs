using HandballTournamentApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HandballTournamentApp.Data;

/// <summary>
/// Rozhranie pre prístup k dátam zápasov v hádzanárskom turnaji.
/// </summary>
public interface IMatchRepository
{
    /// <summary>
    /// Získa všetky zápasy pre daný turnaj.
    /// </summary>
    /// <param name="tournamentId">Identifikátor turnaja.</param>
    /// <returns>Zoznam zápasov v danom turnaji.</returns>
    Task<List<Match>> GetByTournamentAsync(int tournamentId);

    /// <summary>
    /// Získa zápas podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor zápasu.</param>
    /// <returns>Zápas s daným identifikátorom alebo null, ak zápas neexistuje.</returns>
    Task<Match?> GetByIdAsync(int id);

    /// <summary>
    /// Uloží zápas do databázy (vytvorí nový alebo aktualizuje existujúci).
    /// </summary>
    /// <param name="match">Zápas, ktorý má byť uložený.</param>
    /// <returns>Identifikátor uloženého zápasu.</returns>
    Task<int> SaveAsync(Match match);

    /// <summary>
    /// Vymaže zápas podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor zápasu, ktorý má byť vymazaný.</param>
    /// <returns>Počet vymazaných záznamov.</returns>
    Task<int> DeleteAsync(int id);
}
