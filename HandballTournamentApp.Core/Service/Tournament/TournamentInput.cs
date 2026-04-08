using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandballTournamentApp.Service;

/// <summary>
/// Vstupný dátový objekt pre vytvorenie alebo aktualizáciu turnaja.
/// </summary>
/// <param name="Name">Názov turnaja.</param>
/// <param name="Format">Formát turnaja (napr. skupinový, vyraďovací, kombinovaný).</param>
public record TournamentInput(
    string Name,
    string Format
    );