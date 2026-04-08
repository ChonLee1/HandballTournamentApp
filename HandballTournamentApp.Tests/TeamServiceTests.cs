using HandballTournamentApp.Data;
using HandballTournamentApp.Models;
using HandballTournamentApp.Service;
using SQLite;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

public class TeamServiceTests
{
    private readonly ITeamService _sut;
    private readonly ITeamRepository _teamRepo;
    private readonly IPlayerRepository _playerRepo;

    public TeamServiceTests()
    {
        // Arrange global
        SQLiteAsyncConnection conn = SqliteTestHelper.CreateInMemory();
        _teamRepo = new TeamRepository(conn);
        _playerRepo = new PlayerRepository(conn);
        _sut = new TeamService(_teamRepo);
    }

    [Fact]
    public async Task CreateAsync_ValidInput_ReturnsTeamWithId()
    {
        // Act
        var dto = new TeamInput("Test Team", "SK", "logo.png");
        var team = await _sut.CreateAsync(dto);

        // Assert
        Assert.True(team.Id > 0);
        Assert.Equal("Test Team", team.Name);
        Assert.Equal("SK", team.Country);
        Assert.Equal("logo.png", team.LogoPath);
    }

    [Fact]
    public async Task GetAsync_ExistingTeam_ReturnsTeam()
    {
        // Arrange
        var team = await _sut.CreateAsync(new TeamInput("Test Team", "SK"));

        // Act
        var result = await _sut.GetAsync(team.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(team.Id, result.Id);
        Assert.Equal("Test Team", result.Name);
    }

    [Fact]
    public async Task UpdateAsync_ExistingTeam_UpdatesTeam()
    {
        // Arrange
        var team = await _sut.CreateAsync(new TeamInput("Old Name", "SK"));

        // Act
        var updated = await _sut.UpdateAsync(team.Id, new TeamInput("New Name", "CZ", "newlogo.png"));

        // Assert
        Assert.Equal(team.Id, updated.Id);
        Assert.Equal("New Name", updated.Name);
        Assert.Equal("CZ", updated.Country);
    }

    [Fact]
    public async Task ListAsync_ReturnsAllTeams()
    {
        // Arrange
        await _sut.CreateAsync(new TeamInput("Team 1", "SK"));
        await _sut.CreateAsync(new TeamInput("Team 2", "CZ"));

        // Act
        var teams = await _sut.ListAsync();

        // Assert
        Assert.Equal(2, teams.Count);
        Assert.Contains(teams, t => t.Name == "Team 1");
        Assert.Contains(teams, t => t.Name == "Team 2");
    }
}