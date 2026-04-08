using HandballTournamentApp.Models;

namespace HandballTournamentApp.Service;

/// <summary>
/// Vstupný dátový objekt pre vytvorenie alebo aktualizáciu zápasu.
/// </summary>
/// <param name="HomeTeamId">Identifikátor domáceho tímu.</param>
/// <param name="AwayTeamId">Identifikátor hosťujúceho tímu.</param>
/// <param name="ScheduleAt">Dátum a čas naplánovaného zápasu.</param>
/// <param name="TournamentId">Identifikátor turnaja, ku ktorému zápas patrí.</param>
/// <param name="Status">Stav zápasu. Predvolene nastavený na Upcoming (nadchádzajúci).</param>
public record MatchInput(
    int HomeTeamId,
    int AwayTeamId,
    DateTime ScheduleAt,
    int TournamentId,
    MatchStatus Status = MatchStatus.Upcoming 
    );