using HandballTournamentApp.Models;
using HandballTournamentApp.Service;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HandballTournamentApp.Service;

/// <summary>
/// Rozhranie pre službu na správu tímov hádzanej.
/// </summary>
public interface ITeamService
{
    /// <summary>
    /// Získa zoznam všetkých tímov.
    /// </summary>
    /// <returns>Zoznam všetkých tímov.</returns>
    Task<List<Team>> ListAsync();                       

    /// <summary>
    /// Získa tím podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor tímu.</param>
    /// <returns>Tím s daným identifikátorom.</returns>
    Task<Team> GetAsync(int id);                    

    /// <summary>
    /// Vytvorí nový tím na základe vstupných údajov.
    /// </summary>
    /// <param name="dto">Objekt obsahujúci údaje pre vytvorenie tímu.</param>
    /// <returns>Vytvorený tím.</returns>
    Task<Team> CreateAsync(TeamInput dto);         

    /// <summary>
    /// Aktualizuje existujúci tím na základe vstupných údajov.
    /// </summary>
    /// <param name="id">Identifikátor tímu, ktorý sa má aktualizovať.</param>
    /// <param name="dto">Objekt obsahujúci aktualizované údaje tímu.</param>
    /// <returns>Aktualizovaný tím.</returns>
    Task<Team> UpdateAsync(int id, TeamInput dto);  

    /// <summary>
    /// Vymaže tím z databázy podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor tímu, ktorý sa má vymazať.</param>
    /// <returns>Úloha reprezentujúca asynchrónnu operáciu.</returns>
    Task DeleteAsync(int id);                 
}