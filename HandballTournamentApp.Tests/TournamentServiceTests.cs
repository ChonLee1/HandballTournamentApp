using HandballTournamentApp.Data;
using HandballTournamentApp.Models;
using HandballTournamentApp.Service;
using SQLite;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

public class TournamentServiceTests
{
    private readonly ITournamentService _sut;
    private readonly ITournamentRepository _tournamentRepo;

    public TournamentServiceTests()
    {
        // Arrange global
        SQLiteAsyncConnection conn = SqliteTestHelper.CreateInMemory();
        _tournamentRepo = new TournamentRepository(conn);
        _sut = new TournamentService(_tournamentRepo);
    }

    [Fact]
    public async Task CreateAsync_ValidInput_ReturnsTournamentWithId()
    {
        // Act
        var tournament = new Tournament
        {
            Name = "Euro 2024",
            Format = "Robin"
        };
        var result = await _sut.CreateAsync(tournament);

        // Assert
        Assert.True(result.Id > 0);
        Assert.Equal("Euro 2024", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingTournament_ReturnsTournament()
    {
        // Arrange
        var tournament = new Tournament
        {
            Name = "World Cup",
            Format = "Knockout"
        };
        tournament = await _sut.CreateAsync(tournament);

        // Act
        var result = await _sut.GetByIdAsync(tournament.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("World Cup", result.Name);
    }

    [Fact]
    public async Task GetAllAsync_MultipleTournaments_ReturnsAllTournaments()
    {
        // Arrange
        await _sut.CreateAsync(new Tournament { Name = "Tournament 1" });
        await _sut.CreateAsync(new Tournament { Name = "Tournament 2" });

        // Act
        var tournaments = await _sut.GetAllAsync();

        // Assert
        Assert.Equal(2, tournaments.Count());
        Assert.Contains(tournaments, t => t.Name == "Tournament 1");
        Assert.Contains(tournaments, t => t.Name == "Tournament 2");
    }

    [Fact]
    public async Task DeleteAsync_ExistingTournament_RemovesTournament()
    {
        // Arrange
        var tournament = await _sut.CreateAsync(new Tournament { Name = "To Delete" });

        // Act
        await _sut.DeleteAsync(tournament.Id);
        var tournaments = await _sut.GetAllAsync();

        // Assert
        Assert.DoesNotContain(tournaments, t => t.Name == "To Delete");
    }
}