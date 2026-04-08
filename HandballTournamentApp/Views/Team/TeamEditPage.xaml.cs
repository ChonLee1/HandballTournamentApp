using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HandballTournamentApp.Models;
using Microsoft.Maui.Controls;

namespace HandballTournamentApp.Views
{
    public partial class TeamEditPage : ContentPage
    {
        readonly int? _tournamentId;
        readonly int? _teamId;
        Team _team = new Team();
        Player? _selectedPlayer;
        public bool IsPlayerSelected => _selectedPlayer != null;

        public TeamEditPage(int? tournamentId = null, int? teamId = null)
        {
            InitializeComponent();
            _tournamentId = tournamentId;
            _teamId = teamId;
            BindingContext = this;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (_teamId.HasValue)
            {
                _team = await App.Database.GetByIdAsync<Team>(_teamId.Value) ?? new Team();
                NameEntry.Text = _team.Name;
                CountryEntry.Text = _team.Country;
                ImagePathEntry.Text = _team.LogoPath;

                await LoadPlayersAsync();
            }
        }

        async Task LoadPlayersAsync()
        {
            try
            {
                var players = await App.Database.GetAllAsync<Player>();
                var teamPlayers = players.Where(p => p.TeamId == _team.Id).ToList();
                PlayersCollectionView.ItemsSource = teamPlayers;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load players: {ex.Message}", "OK");
            }
        }

        void OnPlayerSelected(object sender, SelectionChangedEventArgs e)
        {
            _selectedPlayer = e.CurrentSelection.FirstOrDefault() as Player;
            OnPropertyChanged(nameof(IsPlayerSelected));
        }

        async void OnAddPlayerClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PlayerEditPage(teamId: _team.Id));
            await LoadPlayersAsync();
        }

        async void OnEditPlayerClicked(object sender, EventArgs e)
        {
            if (_selectedPlayer == null)
                return;

            await Navigation.PushAsync(new PlayerEditPage(playerId: _selectedPlayer.Id, teamId: _team.Id));
            await LoadPlayersAsync();
        }

        async void OnRemovePlayerClicked(object sender, EventArgs e)
        {
            if (_selectedPlayer == null)
                return;

            bool confirmed = await DisplayAlert("Potvrdi",
                $"Naozaj chcete odstráni hráèa {_selectedPlayer.Name}?",
                "Áno", "Nie");

            if (!confirmed)
                return;

            await App.Database.DeleteAsync(_selectedPlayer);

            _selectedPlayer = null;
            OnPropertyChanged(nameof(IsPlayerSelected));

            await LoadPlayersAsync();
        }

        async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameEntry.Text))
            {
                await DisplayAlert("Validation Error", "Team name is required", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(CountryEntry.Text))
            {
                await DisplayAlert("Validation Error", "Country is required", "OK");
                return;
            }

            _team.Name = NameEntry.Text?.Trim() ?? "";
            _team.Country = CountryEntry.Text?.Trim() ?? "";
            _team.LogoPath = ImagePathEntry.Text?.Trim() ?? "";

            await App.Database.InsertOrUpdateAsync(_team);

            if (_tournamentId.HasValue)
            {
                var link = new TournamentTeam
                {
                    TournamentId = _tournamentId.Value,
                    TeamId = _team.Id
                };
                await App.Database.InsertOrUpdateAsync(link);
            }

            await Navigation.PopAsync();
        }

        async void OnCancelClicked(object sender, EventArgs e)
            => await Navigation.PopAsync();
    }
}