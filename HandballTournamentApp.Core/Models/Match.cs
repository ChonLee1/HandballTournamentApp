using System;
using HandballTournamentApp.Models;
using SQLite;

namespace HandballTournamentApp.Models;

/// <summary>
/// Stav zápasu - nadchádzajúci, prebiehajúci alebo ukončený.
/// </summary>
public enum MatchStatus
{
    /// <summary>
    /// Nadchádzajúci zápas, ktorý sa ešte nezačal.
    /// </summary>
    Upcoming,

    /// <summary>
    /// Prebiehajúci zápas.
    /// </summary>
    Live,

    /// <summary>
    /// Ukončený zápas.
    /// </summary>
    Finished
}

/// <summary>
/// Model reprezentujúci zápas medzi dvoma tímami v rámci turnaja.
/// </summary>
public class Match
{
    /// <summary>
    /// Jedinečný identifikátor zápasu.
    /// </summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// Identifikátor domáceho tímu.
    /// </summary>
    public int HomeTeamId { get; set; }

    /// <summary>
    /// Identifikátor hosťujúceho tímu.
    /// </summary>
    public int AwayTeamId { get; set; }

    /// <summary>
    /// Skóre domáceho tímu.
    /// </summary>
    public int HomeTeamScore { get; set; }

    /// <summary>
    /// Skóre hosťujúceho tímu.
    /// </summary>
    public int AwayTeamScore { get; set; }

    /// <summary>
    /// Dátum a čas naplánovaného zápasu.
    /// </summary>
    public DateTime ScheduleAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Aktuálny stav zápasu.
    /// </summary>
    public MatchStatus Status { get; set; } = MatchStatus.Upcoming;

    /// <summary>
    /// Identifikátor turnaja, ku ktorému zápas patrí.
    /// </summary>
    public int TournamentId { get; set; }

    /// <summary>
    /// Referencia na domáci tím. Neukladá sa do databázy.
    /// </summary>
    [Ignore]
    public Team? HomeTeam { get; set; }

    /// <summary>
    /// Referencia na hosťujúci tím. Neukladá sa do databázy.
    /// </summary>
    [Ignore]
    public Team? AwayTeam { get; set; }

    /// <summary>
    /// Indikuje, či je zápas ukončený. Neukladá sa do databázy.
    /// </summary>
    [Ignore]
    public bool IsFinished => Status == MatchStatus.Finished;

    /// <summary>
    /// Textová reprezentácia skóre vo formáte "domáci:hostia". Neukladá sa do databázy.
    /// </summary>
    [Ignore]
    public string ScoreText => $"{HomeTeamScore}:{AwayTeamScore}";
}