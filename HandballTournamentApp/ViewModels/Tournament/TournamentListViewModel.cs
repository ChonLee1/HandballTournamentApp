using HandballTournamentApp.Models;
using HandballTournamentApp.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace HandballTournamentApp.ViewModels;

public class TournamentListViewModel : BindableObject
{
    private readonly ITournamentService _tournamentService;
    private bool _isBusy;
    private Tournament _selectedTournament;

    public ObservableCollection<Tournament> Items { get; }
           = new ObservableCollection<Tournament>();

    public bool IsBusy
    {
        get => _isBusy;
        set { _isBusy = value; OnPropertyChanged(); }
    }
    public Tournament SelectedTournament
    {
        get => _selectedTournament;
        set { _selectedTournament = value; OnPropertyChanged(); }
    }
    public ICommand LoadCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand ItemTappedCommand { get; }

    public TournamentListViewModel(ITournamentService service)
    {
        _tournamentService = service;

        LoadCommand = new Command(async () => await ExecuteLoadAsync());
        AddCommand = new Command(async () =>
            await Shell.Current.GoToAsync(nameof(Views.TournamentEditPage)));

        ItemTappedCommand = new Command<Tournament>(async t =>
            await Shell.Current.GoToAsync(
                $"{nameof(Views.TournamentDetailPage)}?id={t.Id}"));
    }

    private async Task ExecuteLoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        Items.Clear();
        var list = await _tournamentService.GetAllAsync();
        foreach (var t in list) Items.Add(t);

        IsBusy = false;
    }
}
