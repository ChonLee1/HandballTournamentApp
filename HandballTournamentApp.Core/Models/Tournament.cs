using SQLite;


namespace HandballTournamentApp.Models;

/// <summary>
/// Model reprezentujúci hádzanársky turnaj.
/// </summary>
public class Tournament
{
    /// <summary>
    /// Jedinečný identifikátor turnaja.
    /// </summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>
    /// Názov turnaja.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Formát turnaja (napr. skupinový, vyraďovací, kombinovaný).
    /// </summary>
    public string? Format { get; set; }
}