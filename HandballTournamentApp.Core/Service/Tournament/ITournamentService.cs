using HandballTournamentApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandballTournamentApp.Service;

/// <summary>
/// Rozhranie pre službu na správu turnajov hádzanej.
/// </summary>
public interface ITournamentService
{
    /// <summary>
    /// Získa zoznam všetkých turnajov.
    /// </summary>
    /// <returns>Kolekcia všetkých turnajov.</returns>
    Task<IEnumerable<Tournament>> GetAllAsync();

    /// <summary>
    /// Získa turnaj podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor turnaja.</param>
    /// <returns>Turnaj s daným identifikátorom alebo null, ak turnaj neexistuje.</returns>
    Task<Tournament?> GetByIdAsync(int id);

    /// <summary>
    /// Vytvorí nový turnaj v databáze.
    /// </summary>
    /// <param name="tournament">Objekt turnaja, ktorý sa má vytvoriť.</param>
    /// <returns>Vytvorený turnaj s priradeným identifikátorom.</returns>
    Task<Tournament> CreateAsync(Tournament tournament);

    /// <summary>
    /// Aktualizuje existujúci turnaj v databáze.
    /// </summary>
    /// <param name="tournament">Objekt turnaja s aktualizovanými údajmi.</param>
    /// <returns>Aktualizovaný turnaj.</returns>
    Task<Tournament> UpdateAsync(Tournament tournament);

    /// <summary>
    /// Vymaže turnaj z databázy podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor turnaja, ktorý sa má vymazať.</param>
    /// <returns>Úloha reprezentujúca asynchrónnu operáciu.</returns>
    Task DeleteAsync(int id);
}