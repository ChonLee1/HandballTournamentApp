using SQLite;

namespace HandballTournamentApp.Models;

/// <summary>
/// Model reprezentujúci hráča hádzanej.
/// </summary>
// Ak chceš mať vlastný názov tabuľky, pridaj [Table("players")]
public class Player
{
    /// <summary>
    /// Jedinečný identifikátor hráča.
    /// </summary>
    [PrimaryKey, AutoIncrement] public int Id { get; set; }

    /// <summary>
    /// Meno a priezvisko hráča.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Herná pozícia hráča (napr. brankár, pivot, spojka).
    /// </summary>
    public string Position { get; set; }

    /// <summary>
    /// Cesta k fotografii hráča.
    /// </summary>
    public string PhotoPath { get; set; }

    /// <summary>
    /// Identifikátor tímu, ku ktorému hráč patrí.
    /// Slúži ako cudzí kľúč (FK) na tabuľku Team.
    /// </summary>
    public int TeamId { get; set; }
}