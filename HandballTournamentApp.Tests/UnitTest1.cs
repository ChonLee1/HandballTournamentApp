using HandballTournamentApp.Data;
using HandballTournamentApp.Models;
using HandballTournamentApp.Service;
using SQLite;
using System;
using System.Threading.Tasks;
using Xunit;

public class MatchServiceTests
{
    private readonly IMatchService _sut;          // System-Under-Test
    private readonly IMatchRepository _matchRepo;
    private readonly ITeamRepository _teamRepo;

    public MatchServiceTests()
    {
        // ---- Arrange global (spoločné pre všetky testy) ----
        SQLiteAsyncConnection conn = SqliteTestHelper.CreateInMemory();

        // Repozitáre
        _matchRepo = new MatchRepository(conn);
        _teamRepo = new TeamRepository(conn);

        // Vytvor 2 tímy, inak by CreateAsync zlyhalo na validácii
        _teamRepo.SaveAsync(new Team { Name = "Domáci", Country = "SK" }).Wait();
        _teamRepo.SaveAsync(new Team { Name = "Hostia", Country = "CZ" }).Wait();

        _sut = new MatchService(_matchRepo, _teamRepo);
    }

    [Fact]
    public async Task CreateAsync_ValidInput_ReturnsMatchWithId()
    {
        // Act
        var dto = new MatchInput(1, 2, DateTime.UtcNow, TournamentId: 0);
        var match = await _sut.CreateAsync(dto);

        // Assert
        Assert.True(match.Id > 0);
        Assert.Equal(MatchStatus.Upcoming, match.Status);
        Assert.Equal(1, match.HomeTeamId);
        Assert.Equal(2, match.AwayTeamId);
    }

    [Fact]
    public async Task CreateAsync_SameTeams_ThrowsArgumentException()
    {
        var dto = new MatchInput(1, 1, DateTime.UtcNow, 0);

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(dto));
    }

    [Fact]
    public async Task UpdateScoreAsync_AfterCreate_ChangesScore()
    {
        var match = await _sut.CreateAsync(new(1, 2, DateTime.UtcNow, 0));

        // Act
        var updated = await _sut.UpdateScoreAsync(match.Id, 3, 2);

        // Assert
        Assert.Equal(3, updated.HomeTeamScore);
        Assert.Equal(2, updated.AwayTeamScore);
    }

    [Fact]
    public async Task UpdateScoreAsync_FinishedMatch_ThrowsInvalidOperation()
    {
        var match = await _sut.CreateAsync(new(1, 2, DateTime.UtcNow, 0));
        await _sut.SetStatusAsync(match.Id, MatchStatus.Finished);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _sut.UpdateScoreAsync(match.Id, 1, 1));
    }

    [Fact]
    public async Task ListByTournamentAsync_ReturnsOnlyRequested()
    {
        // two matches in tournament 1
        await _sut.CreateAsync(new(1, 2, DateTime.UtcNow, 1));
        await _sut.CreateAsync(new(1, 2, DateTime.UtcNow.AddHours(1), 1));
        // one match in tournament 2
        await _sut.CreateAsync(new(1, 2, DateTime.UtcNow, 2));

        // Act
        var list = await _sut.ListByTournamentAsync(1);

        // Assert
        Assert.Equal(2, list.Count);
        Assert.All(list, m => Assert.Equal(1, m.TournamentId));
    }
}
