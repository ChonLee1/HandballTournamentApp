using HandballTournamentApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandballTournamentApp.Data;

/// <summary>
/// Rozhranie pre prístup k údajom turnajov v databáze.
/// </summary>
public interface ITournamentRepository
{
    /// <summary>
    /// Získa všetky turnaje z databázy.
    /// </summary>
    /// <returns>Kolekcia všetkých turnajov.</returns>
    Task<IEnumerable<Tournament>> GetAllAsync();

    /// <summary>
    /// Získa turnaj podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor turnaja.</param>
    /// <returns>Turnaj s daným identifikátorom.</returns>
    Task<Tournament> GetByIdAsync(int id);

    /// <summary>
    /// Vytvorí nový turnaj v databáze.
    /// </summary>
    /// <param name="tournament">Turnaj, ktorý sa má vytvoriť.</param>
    /// <returns>Počet pridaných riadkov v databáze.</returns>
    Task<int> CreateAsync(Tournament tournament);

    /// <summary>
    /// Aktualizuje existujúci turnaj v databáze.
    /// </summary>
    /// <param name="tournament">Turnaj s aktualizovanými údajmi.</param>
    /// <returns>Počet aktualizovaných riadkov v databáze.</returns>
    Task<int> UpdateAsync(Tournament tournament);

    /// <summary>
    /// Vymaže turnaj z databázy podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor turnaja, ktorý sa má vymazať.</param>
    /// <returns>Počet vymazaných riadkov v databáze.</returns>
    Task<int> DeleteAsync(int id);
}