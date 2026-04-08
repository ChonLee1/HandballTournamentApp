// Core/Services/MatchService.cs
using HandballTournamentApp.Data;
using HandballTournamentApp.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HandballTournamentApp.Service;

/// <summary>
/// Služba pre správu zápasov hádzanárskeho turnaja.
/// Implementuje rozhranie <see cref="IMatchService"/>.
/// </summary>
public class MatchService : IMatchService
{
    private readonly IMatchRepository _repo;
    private readonly ITeamRepository _teamRepo;

    /// <summary>
    /// Inicializuje novú inštanciu triedy <see cref="MatchService"/>.
    /// </summary>
    /// <param name="repo">Repozitár pre prístup k údajom zápasov.</param>
    /// <param name="teamRepo">Repozitár pre prístup k údajom tímov.</param>
    public MatchService(IMatchRepository repo, ITeamRepository teamRepo)
    {
        _repo = repo;
        _teamRepo = teamRepo;
    }

    /// <summary>
    /// Vytvorí nový zápas na základe vstupných údajov.
    /// </summary>
    /// <param name="dto">Objekt obsahujúci údaje pre vytvorenie zápasu.</param>
    /// <returns>Vytvorený zápas.</returns>
    /// <exception cref="ArgumentException">Vyhodená, ak sú domáci a hostia rovnaký tím alebo ak niektorý z tímov neexistuje.</exception>
    public async Task<Match> CreateAsync(MatchInput dto)
    {
        if (dto.HomeTeamId == dto.AwayTeamId)
            throw new ArgumentException("Domáci a hostia musia byť rozdielne tímy.");

        // (vol.) over, či tímy existujú
        if (await _teamRepo.GetByIdAsync(dto.HomeTeamId) is null
         || await _teamRepo.GetByIdAsync(dto.AwayTeamId) is null)
            throw new ArgumentException("Neexistujúci tím.");

        var m = new Match
        {
            HomeTeamId = dto.HomeTeamId,
            AwayTeamId = dto.AwayTeamId,
            ScheduleAt = dto.ScheduleAt,
            TournamentId = dto.TournamentId,
            Status = MatchStatus.Upcoming
        };
        await _repo.SaveAsync(m);
        return m;
    }

    /// <summary>
    /// Aktualizuje skóre existujúceho zápasu.
    /// </summary>
    /// <param name="id">Identifikátor zápasu.</param>
    /// <param name="home">Nové skóre domáceho tímu.</param>
    /// <param name="away">Nové skóre hosťujúceho tímu.</param>
    /// <returns>Aktualizovaný zápas.</returns>
    /// <exception cref="ArgumentException">Vyhodená, ak zápas s daným identifikátorom neexistuje.</exception>
    /// <exception cref="InvalidOperationException">Vyhodená, ak sa pokúšame zmeniť skóre už ukončeného zápasu.</exception>
    public async Task<Match> UpdateScoreAsync(int id, int home, int away)
    {
        var m = await _repo.GetByIdAsync(id) ?? throw new ArgumentException("Match not found");
        if (m.Status == MatchStatus.Finished)
            throw new InvalidOperationException("Finished match score cannot be changed.");

        m.HomeTeamScore = home; m.AwayTeamScore = away;
        await _repo.SaveAsync(m);
        return m;
    }

    /// <summary>
    /// Nastaví stav zápasu (nadchádzajúci, prebiehajúci, ukončený).
    /// </summary>
    /// <param name="id">Identifikátor zápasu.</param>
    /// <param name="s">Nový stav zápasu.</param>
    /// <returns>Úloha reprezentujúca asynchrónnu operáciu.</returns>
    /// <exception cref="ArgumentException">Vyhodená, ak zápas s daným identifikátorom neexistuje.</exception>
    public async Task SetStatusAsync(int id, MatchStatus s)
    {
        var m = await _repo.GetByIdAsync(id) ?? throw new ArgumentException("Match not found");
        m.Status = s;
        await _repo.SaveAsync(m);
    }

    /// <summary>
    /// Získa zoznam všetkých zápasov v rámci konkrétneho turnaja.
    /// </summary>
    /// <param name="tid">Identifikátor turnaja.</param>
    /// <returns>Zoznam zápasov patriacich k danému turnaju.</returns>
    public Task<List<Match>> ListByTournamentAsync(int tid) =>
        _repo.GetByTournamentAsync(tid);
}