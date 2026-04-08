using HandballTournamentApp.Data;
using HandballTournamentApp.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HandballTournamentApp.Services;

public class TeamService : ITeamService
{
    private readonly ITeamRepository _repo;

    public TeamService(ITeamRepository repo) => _repo = repo;

    /*----------- READ ----------*/

    public Task<List<Team>> ListAsync() => _repo.GetAllAsync();

    public async Task<Team> GetAsync(int id) =>
        await _repo.GetByIdAsync(id)
            ?? throw new ArgumentException($"Team {id} not found");

    /*----------- CREATE --------*/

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

    public Task DeleteAsync(int id) => _repo.DeleteAsync(id);

    /*----------- VALIDATE ------*/

    private static void Validate(TeamInput dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Team name is required");

        if (string.IsNullOrWhiteSpace(dto.Country) || dto.Country.Length != 2)
            throw new ArgumentException("Country must be ISO-2 code (e.g. \"SK\")");
    }
}