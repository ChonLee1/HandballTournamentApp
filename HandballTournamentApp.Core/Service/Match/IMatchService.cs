using HandballTournamentApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HandballTournamentApp.Service;

/// <summary>
/// Rozhranie pre službu na správu zápasov.
/// </summary>
public interface IMatchService
{
    /// <summary>
    /// Vytvorí nový zápas na základe vstupných údajov.
    /// </summary>
    /// <param name="dto">Objekt obsahujúci údaje pre vytvorenie zápasu.</param>
    /// <returns>Vytvorený zápas.</returns>
    Task<Match> CreateAsync(MatchInput dto);

    /// <summary>
    /// Aktualizuje skóre existujúceho zápasu.
    /// </summary>
    /// <param name="id">Identifikátor zápasu.</param>
    /// <param name="home">Nové skóre domáceho tímu.</param>
    /// <param name="away">Nové skóre hosťujúceho tímu.</param>
    /// <returns>Aktualizovaný zápas.</returns>
    Task<Match> UpdateScoreAsync(int id, int home, int away);

    /// <summary>
    /// Nastaví stav zápasu (nadchádzajúci, prebiehajúci, ukončený).
    /// </summary>
    /// <param name="id">Identifikátor zápasu.</param>
    /// <param name="status">Nový stav zápasu.</param>
    /// <returns>Úloha reprezentujúca asynchrónnu operáciu.</returns>
    Task SetStatusAsync(int id, MatchStatus status);

    /// <summary>
    /// Získa zoznam všetkých zápasov v rámci konkrétneho turnaja.
    /// </summary>
    /// <param name="tournamentId">Identifikátor turnaja.</param>
    /// <returns>Zoznam zápasov patriacich k danému turnaju.</returns>
    Task<List<Match>> ListByTournamentAsync(int tournamentId);
}