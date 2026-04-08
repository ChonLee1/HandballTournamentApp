using HandballTournamentApp.Data;
using HandballTournamentApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandballTournamentApp.Service;

/// <summary>
/// Služba pre správu turnajov hádzanej.
/// Implementuje rozhranie <see cref="ITournamentService"/>.
/// </summary>
public class TournamentService : ITournamentService
{
    private readonly ITournamentRepository _repo;

    /// <summary>
    /// Inicializuje novú inštanciu triedy <see cref="TournamentService"/>.
    /// </summary>
    /// <param name="repo">Repozitár pre prístup k údajom turnajov.</param>
    public TournamentService(ITournamentRepository repo)
    {
        _repo = repo;
    }

    /// <summary>
    /// Vytvorí nový turnaj v databáze.
    /// </summary>
    /// <param name="tournament">Objekt turnaja, ktorý sa má vytvoriť.</param>
    /// <returns>Vytvorený turnaj s priradeným identifikátorom.</returns>
    public async Task<Tournament> CreateAsync(Tournament tournament)
    {
        await _repo.CreateAsync(tournament);
        return tournament;
    }

    /// <summary>
    /// Vymaže turnaj z databázy podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor turnaja, ktorý sa má vymazať.</param>
    /// <returns>Úloha reprezentujúca asynchrónnu operáciu.</returns>
    public Task DeleteAsync(int id) =>
        _repo.DeleteAsync(id);

    /// <summary>
    /// Získa zoznam všetkých turnajov.
    /// </summary>
    /// <returns>Kolekcia všetkých turnajov.</returns>
    public Task<IEnumerable<Tournament>> GetAllAsync() =>
        _repo.GetAllAsync();

    /// <summary>
    /// Získa turnaj podľa jeho identifikátora.
    /// </summary>
    /// <param name="id">Identifikátor turnaja.</param>
    /// <returns>Turnaj s daným identifikátorom alebo null, ak turnaj neexistuje.</returns>
    public async Task<Tournament?> GetByIdAsync(int id)
    {
        var tournament = await _repo.GetByIdAsync(id);
        if (tournament == null)
            return null;
        return tournament;
    }

    /// <summary>
    /// Aktualizuje existujúci turnaj v databáze.
    /// </summary>
    /// <param name="tournament">Objekt turnaja s aktualizovanými údajmi.</param>
    /// <returns>Aktualizovaný turnaj.</returns>
    public async Task<Tournament> UpdateAsync(Tournament tournament)
    {
        await _repo.UpdateAsync(tournament);
        return tournament;
    }
}