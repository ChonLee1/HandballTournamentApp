using HandballTournamentApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HandballTournamentApp.Service;

/// <summary>
/// Rozhranie pre službu na správu hráčov hádzanej.
/// </summary>
public interface IPlayerService
{
    /// <summary>
    /// Získa zoznam všetkých hráčov.
    /// </summary>
    /// <returns>Zoznam všetkých hráčov.</returns>
    Task<List<Player>> ListAsync();

    /// <summary>
    /// Získa zoznam všetkých hráčov patriacich k danému tímu.
    /// </summary>
    /// <param name="teamId">Identifikátor tímu.</param>
    /// <returns>Zoznam hráčov patriacich k danému tímu.</returns>
    Task<List<Player>> ListByTeamAsync(int teamId); 

    /// <summary>
    /// Získa hráča podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor hráča.</param>
    /// <returns>Hráč s daným identifikátorom alebo null, ak hráč neexistuje.</returns>
    Task<Player?> GetAsync(int id); 

    /// <summary>
    /// Vytvorí nového hráča na základe vstupných údajov.
    /// </summary>
    /// <param name="dto">Objekt obsahujúci údaje pre vytvorenie hráča.</param>
    /// <returns>Vytvorený hráč.</returns>
    Task<Player> CreateAsync(PlayerInput dto);

    /// <summary>
    /// Aktualizuje existujúceho hráča na základe vstupných údajov.
    /// </summary>
    /// <param name="id">Identifikátor hráča, ktorý sa má aktualizovať.</param>
    /// <param name="dto">Objekt obsahujúci aktualizované údaje hráča.</param>
    /// <returns>Aktualizovaný hráč.</returns>
    Task<Player> UpdateAsync(int id, PlayerInput dto);

    /// <summary>
    /// Vymaže hráča z databázy.
    /// </summary>
    /// <param name="player">Hráč, ktorý sa má vymazať.</param>
    /// <returns>Úloha reprezentujúca asynchrónnu operáciu.</returns>
    Task DeleteAsync(Player player);
}