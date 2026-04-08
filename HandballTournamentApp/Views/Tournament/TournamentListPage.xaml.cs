using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using HandballTournamentApp.Models;
using Microsoft.Maui.Controls;

namespace HandballTournamentApp.Views
{
    public partial class TournamentListPage : ContentPage
    {
        public ObservableCollection<Tournament> Tournaments { get; } = new ObservableCollection<Tournament>();
        public bool IsItemSelected { get; set; }
        private Tournament _selectedTournament;

        public TournamentListPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadDataAsync();
        }

        async Task LoadDataAsync()
        {
            try
            {
                // NaËÌtaj vöetky turnaje genericky
                var list = await App.Database.GetAllAsync<Tournament>();

                // Clear and refill the observable collection
                Tournaments.Clear();
                foreach (var tournament in list)
                {
                    Tournaments.Add(tournament);
                }

                TournamentsView.ItemsSource = Tournaments;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Nepodarilo sa naËÌtaù turnaje:\n{ex.Message}", "OK");
            }
        }

        void OnRefreshClicked(object sender, EventArgs e)
        {
            // Pull-to-refresh simul·cia
            _ = LoadDataAsync();
        }

        async void OnAddClicked(object sender, EventArgs e)
        {
            // Naviguj na str·nku pridania novÈho turnaja
            await Navigation.PushAsync(new TournamentEditPage());
        }

        async void OnTournamentSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count > 0)
            {
                _selectedTournament = e.CurrentSelection[0] as Tournament;
                IsItemSelected = true;
                OnPropertyChanged(nameof(IsItemSelected));

                // Naviguj na detail zvolenÈho turnaja
                await Navigation.PushAsync(new TournamentDetailPage(_selectedTournament.Id));
                TournamentsView.SelectedItem = null;

                // Reset selection state
                _selectedTournament = null;
                IsItemSelected = false;
                OnPropertyChanged(nameof(IsItemSelected));
            }
        }

        public Command DeleteTournamentCommand => new Command(async () =>
        {
            if (_selectedTournament != null)
            {
                bool answer = await DisplayAlert("Potvrdenie",
                    $"Naozaj chcete odstr·niù turnaj '{_selectedTournament.Name}'?",
                    "¡no", "Nie");

                if (answer)
                {
                    // Delete from database
                    await App.Database.DeleteAsync(_selectedTournament);

                    // Update the UI
                    Tournaments.Remove(_selectedTournament);
                    _selectedTournament = null;
                    IsItemSelected = false;
                    OnPropertyChanged(nameof(IsItemSelected));
                }
            }
        });
    }
}