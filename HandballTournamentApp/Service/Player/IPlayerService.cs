using HandballTournamentApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HandballTournamentApp.Service;

public interface IPlayerService
{
    Task<List<Player>> ListAsync();
    Task<List<Player>> ListByTeamAsync(int teamId); // READ všetkých hráčov v tíme
    Task<Player?> GetAsync(int id); // READ 1 hráča podľa Id
    Task<Player> CreateAsync(PlayerInput dto); // CREATE nového hráča
    Task<Player> UpdateAsync(int id, PlayerInput dto); // UPDATE existujúceho hráča
    Task DeleteAsync(Player player); // DELETE hráča podľa Id
}
