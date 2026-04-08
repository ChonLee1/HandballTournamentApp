using System.Collections.Generic;
using HandballTournamentApp.Models;
using SQLite;

namespace HandballTournamentApp.Models;

/// <summary>
/// Model reprezentujúci hádzanársky tím.
/// </summary>
public class Team
{
    /// <summary>
    /// Jedinečný identifikátor tímu.
    /// </summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// Názov tímu.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Krajina tímu - ISO kód alebo text (napr. "SK").
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// Cesta k logu tímu (lokálna cesta alebo URL).
    /// </summary>
    public string? LogoPath { get; set; }

    /// <summary>
    /// Navigačný zoznam hráčov patriacich k tomuto tímu.
    /// Táto vlastnosť sa fyzicky neukladá do databázovej tabuľky.
    /// </summary>
    [Ignore]                            
    public IList<Player> Players { get; set; } = new List<Player>();
}