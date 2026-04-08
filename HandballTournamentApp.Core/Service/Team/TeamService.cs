using HandballTournamentApp.Data;
using HandballTournamentApp.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HandballTournamentApp.Service;

/// <summary>
/// Služba pre správu tímov hádzanej.
/// Implementuje rozhranie <see cref="ITeamService"/>.
/// </summary>
public class TeamService : ITeamService
{
    private readonly ITeamRepository _repo;

    /// <summary>
    /// Inicializuje novú inštanciu triedy <see cref="TeamService"/>.
    /// </summary>
    /// <param name="repo">Repozitár pre prístup k údajom tímov.</param>
    public TeamService(ITeamRepository repo) => _repo = repo;

    /*----------- READ ----------*/

    /// <summary>
    /// Získa zoznam všetkých tímov.
    /// </summary>
    /// <returns>Zoznam všetkých tímov.</returns>
    public Task<List<Team>> ListAsync() => _repo.GetAllAsync();

    /// <summary>
    /// Získa tím podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor tímu.</param>
    /// <returns>Tím s daným identifikátorom.</returns>
    /// <exception cref="ArgumentException">Vyhodená, ak tím s daným identifikátorom neexistuje.</exception>
    public async Task<Team> GetAsync(int id) =>
        await _repo.GetByIdAsync(id)
            ?? throw new ArgumentException($"Team {id} not found");

    /*----------- CREATE --------*/

    /// <summary>
    /// Vytvorí nový tím na základe vstupných údajov.
    /// </summary>
    /// <param name="dto">Objekt obsahujúci údaje pre vytvorenie tímu.</param>
    /// <returns>Vytvorený tím.</returns>
    /// <exception cref="ArgumentException">Vyhodená, ak vstupné údaje nie sú platné.</exception>
    public async Task<Team> CreateAsync(TeamInput dto)
    {
        Validate(dto);

        var entity = new Team
        {
            Name = dto.Name.Trim(),
            Country = dto.Country.Trim().ToUpper(),
            LogoPath = dto.LogoPath
        };

        await _repo.SaveAsync(entity);
        return entity;
    }

    /*----------- UPDATE --------*/

    /// <summary>
    /// Aktualizuje existujúci tím na základe vstupných údajov.
    /// </summary>
    /// <param name="id">Identifikátor tímu, ktorý sa má aktualizovať.</param>
    /// <param name="dto">Objekt obsahujúci aktualizované údaje tímu.</param>
    /// <returns>Aktualizovaný tím.</returns>
    /// <exception cref="ArgumentException">Vyhodená, ak tím s daným identifikátorom neexistuje alebo ak vstupné údaje nie sú platné.</exception>
    public async Task<Team> UpdateAsync(int id, TeamInput dto)
    {
        Validate(dto);

        var existing = await _repo.GetByIdAsync(id)
                      ?? throw new ArgumentException($"Team {id} not found");

        existing.Name = dto.Name.Trim();
        existing.Country = dto.Country.Trim().ToUpper();
        existing.LogoPath = dto.LogoPath;

        await _repo.SaveAsync(existing);
        return existing;
    }

    /*----------- DELETE --------*/

    /// <summary>
    /// Vymaže tím z databázy podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor tímu, ktorý sa má vymazať.</param>
    /// <returns>Úloha reprezentujúca asynchrónnu operáciu.</returns>
    public Task DeleteAsync(int id) => _repo.DeleteAsync(id);

    /*----------- VALIDATE ------*/

    /// <summary>
    /// Validuje vstupné údaje tímu.
    /// </summary>
    /// <param name="dto">Objekt obsahujúci údaje tímu na validáciu.</param>
    /// <exception cref="ArgumentException">Vyhodená, ak názov tímu chýba alebo ak krajina nie je zadaná ako dvojznakový ISO kód.</exception>
    private static void Validate(TeamInput dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Team name is required");

        if (string.IsNullOrWhiteSpace(dto.Country) || dto.Country.Length != 2)
            throw new ArgumentException("Country must be ISO-2 code (e.g. \"SK\")");
    }
}