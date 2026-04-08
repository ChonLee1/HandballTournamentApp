using HandballTournamentApp.Data;
using HandballTournamentApp.Models;
using HandballTournamentApp.Service;
using SQLite;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

public class PlayerServiceTests
{
    private readonly IPlayerService _sut;
    private readonly IPlayerRepository _playerRepo;
    private readonly ITeamRepository _teamRepo;
    private int _teamId;

    public PlayerServiceTests()
    {
        // Arrange global
        SQLiteAsyncConnection conn = SqliteTestHelper.CreateInMemory();
        _playerRepo = new PlayerRepository(conn);
        _teamRepo = new TeamRepository(conn);
        _sut = new PlayerService(_playerRepo);

        // Create a team for player tests
        _teamId = _teamRepo.SaveAsync(new Team { Name = "Test Team", Country = "SK" }).Result;
    }

    [Fact]
    public async Task CreateAsync_ValidInput_ReturnsPlayerWithId()
    {
        // Act
        var dto = new PlayerInput("John Doe", "Goalkeeper", "photo.jpg", _teamId );
        var player = await _sut.CreateAsync(dto);

        // Assert
        Assert.True(player.Id > 0);
        Assert.Equal("John Doe", player.Name);
        Assert.Equal("Goalkeeper", player.Position);
        Assert.Equal(_teamId, player.TeamId);
    }

    [Fact]
    public async Task GetAsync_ExistingPlayer_ReturnsPlayer()
    {
        // Arrange
        var dto = new PlayerInput("Jane Smith", "Wing", "photo.jpg", _teamId);
        var player = await _sut.CreateAsync(dto);

        // Act
        var result = await _sut.GetAsync(player.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(player.Id, result.Id);
        Assert.Equal("Jane Smith", result.Name);
    }

    [Fact]
    public async Task ListByTeamAsync_ReturnsTeamPlayers()
    {
        // Arrange
        await _sut.CreateAsync(new PlayerInput("Player 1", "Wing", "photo.jpg", _teamId));
        await _sut.CreateAsync(new PlayerInput("Player 2", "Back", "photo.jpg", _teamId));

        // Create a player in a different team
        var team2 = new Team { Name = "Team 2", Country = "CZ" };
        var team2Id = await _teamRepo.SaveAsync(team2); 
        await _sut.CreateAsync(new PlayerInput("Player 3", "Pivot", "photo.jpg", team2Id));

        // Act
        var players = await _sut.ListByTeamAsync(_teamId);

        // Assert
        Assert.Equal(2, players.Count);
        Assert.All(players, p => Assert.Equal(_teamId, p.TeamId));
    }
}