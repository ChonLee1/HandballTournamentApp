namespace HandballTournamentApp.Services;

/// <summary>
/// Dáta prichádzajúce z UI alebo API pri vytváraní / úprave tímu.
/// </summary>
public record TeamInput(
    string Name,
    string Country,
    string LogoPath = ""        // voliteľné
);