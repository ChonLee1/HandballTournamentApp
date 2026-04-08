using HandballTournamentApp.Data;
using HandballTournamentApp.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HandballTournamentApp.Service;

public class PlayerService : IPlayerService
{
    private readonly IPlayerRepository _repo;

    public PlayerService(IPlayerRepository repo) => _repo = repo;
    /* ----------- READ ----------*/
    public Task<List<Player>> ListAsync() =>
        _repo.GetAllAsync();
    public Task<List<Player>> ListByTeamAsync(int teamId) =>
        _repo.GetByTeamAsync(teamId);

    public async Task<Player?> GetAsync(int id) =>
        await _repo.GetByIdAsync(id)
            ?? throw new ArgumentException($"Player {id} not found");

    /* ----------- CREATE --------*/
    public async Task<Player> CreateAsync(PlayerInput dto) {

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

    public async Task<Player> UpdateAsync(int id, PlayerInput dto) {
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
    public Task DeleteAsync(Player player) =>
        _repo.DeleteAsync(player);

    /* ----------- VALIDATE ------*/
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
