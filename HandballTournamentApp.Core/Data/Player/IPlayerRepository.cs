using System.Collections.Generic;
using System.Threading.Tasks;
using HandballTournamentApp.Models;

namespace HandballTournamentApp.Data;

/// <summary>
/// Rozhranie pre prístup k údajom hráčov v databáze.
/// </summary>
public interface IPlayerRepository
{
    /// <summary>
    /// Získa všetkých hráčov z databázy.
    /// </summary>
    /// <returns>Zoznam všetkých hráčov.</returns>
    Task<List<Player>> GetAllAsync();

    /// <summary>
    /// Získa všetkých hráčov patriacich k danému tímu.
    /// </summary>
    /// <param name="teamId">Identifikátor tímu.</param>
    /// <returns>Zoznam hráčov patriacich k danému tímu.</returns>
    Task<List<Player>> GetByTeamAsync(int teamId);

    /// <summary>
    /// Získa hráča podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor hráča.</param>
    /// <returns>Hráč s daným identifikátorom alebo null, ak hráč neexistuje.</returns>
    Task<Player?> GetByIdAsync(int id);

    /// <summary>
    /// Uloží alebo aktualizuje hráča v databáze.
    /// </summary>
    /// <param name="player">Hráč, ktorý sa má uložiť alebo aktualizovať.</param>
    /// <returns>Počet ovplyvnených riadkov v databáze.</returns>
    Task<int> SaveAsync(Player player);

    /// <summary>
    /// Vymaže hráča z databázy.
    /// </summary>
    /// <param name="player">Hráč, ktorý sa má vymazať.</param>
    /// <returns>Počet vymazaných riadkov v databáze.</returns>
    Task<int> DeleteAsync(Player player);       
}