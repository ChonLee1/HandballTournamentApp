using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandballTournamentApp.Service;

/// <summary>
/// Vstupný dátový objekt pre vytvorenie alebo aktualizáciu hráča.
/// </summary>
/// <param name="Name">Meno a priezvisko hráča.</param>
/// <param name="Position">Herná pozícia hráča (napr. brankár, pivot, spojka).</param>
/// <param name="PhotoPath">Cesta k fotografii hráča.</param>
/// <param name="TeamId">Identifikátor tímu, ku ktorému hráč patrí.</param>
public record PlayerInput(
    string Name,
    string Position,
    string PhotoPath,
    int TeamId
);