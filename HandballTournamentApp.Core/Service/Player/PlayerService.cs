using HandballTournamentApp.Data;
using HandballTournamentApp.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HandballTournamentApp.Service;

/// <summary>
/// Služba pre správu hráčov hádzanej.
/// Implementuje rozhranie <see cref="IPlayerService"/>.
/// </summary>
public class PlayerService : IPlayerService
{
    private readonly IPlayerRepository _repo;

    /// <summary>
    /// Inicializuje novú inštanciu triedy <see cref="PlayerService"/>.
    /// </summary>
    /// <param name="repo">Repozitár pre prístup k údajom hráčov.</param>
    public PlayerService(IPlayerRepository repo) => _repo = repo;

    /* ----------- READ ----------*/

    /// <summary>
    /// Získa zoznam všetkých hráčov.
    /// </summary>
    /// <returns>Zoznam všetkých hráčov.</returns>
    public Task<List<Player>> ListAsync() =>
        _repo.GetAllAsync();

    /// <summary>
    /// Získa zoznam všetkých hráčov patriacich k danému tímu.
    /// </summary>
    /// <param name="teamId">Identifikátor tímu.</param>
    /// <returns>Zoznam hráčov patriacich k danému tímu.</returns>
    public Task<List<Player>> ListByTeamAsync(int teamId) =>
        _repo.GetByTeamAsync(teamId);

    /// <summary>
    /// Získa hráča podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor hráča.</param>
    /// <returns>Hráč s daným identifikátorom.</returns>
    /// <exception cref="ArgumentException">Vyhodená, ak hráč s daným identifikátorom neexistuje.</exception>
    public async Task<Player?> GetAsync(int id) =>
        await _repo.GetByIdAsync(id)
            ?? throw new ArgumentException($"Player {id} not found");

    /* ----------- CREATE --------*/

    /// <summary>
    /// Vytvorí nového hráča na základe vstupných údajov.
    /// </summary>
    /// <param name="dto">Objekt obsahujúci údaje pre vytvorenie hráča.</param>
    /// <returns>Vytvorený hráč.</returns>
    /// <exception cref="ArgumentException">Vyhodená, ak vstupné údaje nie sú platné.</exception>
    public async Task<Player> CreateAsync(PlayerInput dto)
    {

        Validate(dto);

        var entity = new Player
        {
            Name = dto.Name.Trim(),
            Position = dto.Position.Trim(),
            PhotoPath = dto.PhotoPath?.Trim() ?? string.Empty,
            TeamId = dto.TeamId
        };

        await _repo.SaveAsync(entity);
        return entity;
    }

    /* ----------- UPDATE --------*/

    /// <summary>
    /// Aktualizuje existujúceho hráča na základe vstupných údajov.
    /// </summary>
    /// <param name="id">Identifikátor hráča, ktorý sa má aktualizovať.</param>
    /// <param name="dto">Objekt obsahujúci aktualizované údaje hráča.</param>
    /// <returns>Aktualizovaný hráč.</returns>
    /// <exception cref="ArgumentException">Vyhodená, ak hráč s daným identifikátorom neexistuje alebo ak vstupné údaje nie sú platné.</exception>
    public async Task<Player> UpdateAsync(int id, PlayerInput dto)
    {
        Validate(dto);

        var player = await _repo.GetByIdAsync(id)
            ?? throw new ArgumentException($"Player {id} not found");

        player.Name = dto.Name.Trim();
        player.Position = dto.Position.Trim();
        player.PhotoPath = dto.PhotoPath?.Trim() ?? string.Empty;
        player.TeamId = dto.TeamId;

        await _repo.SaveAsync(player);
        return player;
    }

    /* ----------- DELETE --------*/

    /// <summary>
    /// Vymaže hráča z databázy.
    /// </summary>
    /// <param name="player">Hráč, ktorý sa má vymazať.</param>
    /// <returns>Úloha reprezentujúca asynchrónnu operáciu.</returns>
    public Task DeleteAsync(Player player) =>
        _repo.DeleteAsync(player);

    /* ----------- VALIDATE ------*/

    /// <summary>
    /// Validuje vstupné údaje hráča.
    /// </summary>
    /// <param name="dto">Objekt obsahujúci údaje hráča na validáciu.</param>
    /// <exception cref="ArgumentException">Vyhodená, ak niektoré povinné údaje chýbajú alebo sú neplatné.</exception>
    private static void Validate(PlayerInput dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Name is required.");

        if (string.IsNullOrWhiteSpace(dto.Position))
            throw new ArgumentException("Position is required.");

        if (dto.TeamId < 0)
            throw new ArgumentException("TeamId must be zero or positive.");
    }
}