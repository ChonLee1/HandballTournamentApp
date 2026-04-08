namespace HandballTournamentApp.Service;

/// <summary>
/// Dáta prichádzajúce z UI alebo API pri vytváraní / úprave tímu.
/// Slúži ako vstupný objekt pre služby pracujúce s tímami.
/// </summary>
/// <param name="Name">Názov tímu.</param>
/// <param name="Country">Krajina tímu - ISO kód alebo text (napr. "SK").</param>
/// <param name="LogoPath">Cesta k logu tímu (lokálna cesta alebo URL). Voliteľný parameter.</param>
public record TeamInput(
    string Name,
    string Country,
    string LogoPath = ""   
);