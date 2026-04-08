using HandballTournamentApp.Data;
using HandballTournamentApp.Models;
using SQLite;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

public class RepositoryTests
{
    private readonly SQLiteAsyncConnection _connection;

    public RepositoryTests()
    {
        _connection = SqliteTestHelper.CreateInMemory();
    }

    [Fact]
    public async Task TournamentRepository_CrudOperations_WorkCorrectly()
    {
        // Arrange
        var repo = new TournamentRepository(_connection);
        var tournament = new Tournament { Name = "Test Tournament" };

        // Act - Create
        await repo.CreateAsync(tournament);

        // Assert - Create
        var tournaments = await repo.GetAllAsync();
        var saved = tournaments.First();
        Assert.True(saved.Id > 0);
        Assert.Equal("Test Tournament", saved.Name);

        // Act - Update
        saved.Name = "Updated Tournament";
        await repo.UpdateAsync(saved);

        // Assert - Update
        var updated = (await repo.GetAllAsync()).First();
        Assert.Equal("Updated Tournament", updated.Name);

        // Act - Delete
        await repo.DeleteAsync(saved.Id);

        // Assert - Delete
        var afterDelete = await repo.GetAllAsync();
        Assert.Empty(afterDelete);
    }

    [Fact]
    public async Task TeamRepository_GetWithPlayers_ReturnsTeamWithPlayers()
    {
        // Arrange
        var teamRepo = new TeamRepository(_connection);
        var playerRepo = new PlayerRepository(_connection);

        var team = new Team { Name = "Test Team", Country = "SK" };
        await teamRepo.SaveAsync(team);

        // Add players to the team
        await playerRepo.SaveAsync(new Player { Name = "Player 1", TeamId = team.Id });
        await playerRepo.SaveAsync(new Player { Name = "Player 2", TeamId = team.Id });

        // Act
        var teamWithPlayers = await teamRepo.GetWithPlayersAsync(team.Id);

        // Assert
        Assert.NotNull(teamWithPlayers);
        Assert.Equal(2, teamWithPlayers.Players.Count);
        Assert.Contains(teamWithPlayers.Players, p => p.Name == "Player 1");
        Assert.Contains(teamWithPlayers.Players, p => p.Name == "Player 2");
    }
}