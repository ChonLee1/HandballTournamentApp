using Microsoft.Maui.Controls;
using HandballTournamentApp.Models;
using System.Collections.ObjectModel;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HandballTournamentApp.Views
{
    public partial class HomePage : ContentPage
    {
        public ObservableCollection<Tournament> Tournaments { get; } = new ObservableCollection<Tournament>();
        public bool IsItemSelected { get; set; }
        private Tournament _selectedTournament;
        private string _searchText;

        public HomePage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await RefreshTournaments();
        }

        private async Task RefreshTournaments()
        {
            try
            {
                // Get all tournaments from the database
                var list = await App.Database.GetAllAsync<Tournament>();

                Tournaments.Clear();
                foreach (var tournament in list)
                {
                    // Apply search filter if set
                    if (string.IsNullOrEmpty(_searchText) ||
                        tournament.Name.Contains(_searchText, StringComparison.OrdinalIgnoreCase))
                    {
                        Tournaments.Add(tournament);
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load tournaments: {ex.Message}", "OK");
            }
        }

        private void OnTournamentSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count > 0 && e.CurrentSelection[0] is Tournament tournament)
            {
                _selectedTournament = tournament;
                IsItemSelected = true;
            }
            else
            {
                _selectedTournament = null; // Explicitly set to null for nullable reference type
                IsItemSelected = false;
            }
            OnPropertyChanged(nameof(IsItemSelected));
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            _searchText = e.NewTextValue;
            _ = RefreshTournaments();
        }

        // Navigation Command
        public Command<string> NavigateCommand => new Command<string>(async (destination) => {
            try
            {
                switch (destination)
                {
                    case "tournaments":
                        await Navigation.PushAsync(new TournamentListPage());
                        break;
                    case "teams":
                        await Navigation.PushAsync(new TeamListPage());
                        break;
                    case "players":
                        await Navigation.PushAsync(new PlayerListPage());
                        break;
                        // Add other cases as needed
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Navigation Error", ex.Message, "OK");
            }
        });

        // Add Tournament Command
        public Command AddTournamentCommand => new Command(async () => {
            await Navigation.PushAsync(new TournamentEditPage());
        });

        // Edit Tournament Command
        public Command<Tournament> EditTournamentCommand => new Command<Tournament>(async (tournament) => {
            if (tournament != null)
                await Navigation.PushAsync(new TournamentEditPage(tournament.Id));
        });

        // Delete Tournament Command
        public Command<Tournament> DeleteTournamentCommand => new Command<Tournament>(async (tournament) => {
            if (tournament == null) return;

            bool answer = await DisplayAlert("Confirm",
                $"Are you sure you want to delete tournament '{tournament.Name}'?",
                "Yes", "No");

            if (answer)
            {
                await App.Database.DeleteAsync(tournament);
                Tournaments.Remove(tournament);
            }
        });

        // Add Team To Tournament Command
        public Command<Tournament> AddTeamToTournamentCommand => new Command<Tournament>(async (tournament) => {
            if (tournament != null)
                await Navigation.PushAsync(new TournamentDetailPage(tournament.Id));
        });

        // Refresh Command
        public Command RefreshCommand => new Command(() => {
            _ = RefreshTournaments();
        });
    }
}