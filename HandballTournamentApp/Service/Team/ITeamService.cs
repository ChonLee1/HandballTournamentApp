using HandballTournamentApp.Models;
using HandballTournamentApp.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HandballTournamentApp.Services;

public interface ITeamService
{
    Task<List<Team>> ListAsync();                         // READ všetky
    Task<Team> GetAsync(int id);                    // READ 1
    Task<Team> CreateAsync(TeamInput dto);          // CREATE
    Task<Team> UpdateAsync(int id, TeamInput dto);  // UPDATE
    Task DeleteAsync(int id);                 // DELETE
}