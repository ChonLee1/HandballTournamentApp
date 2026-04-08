using System;
using System.Linq;
using System.Threading.Tasks;
using HandballTournamentApp.Models;
using Microsoft.Maui.Controls;

namespace HandballTournamentApp.Views
{
    public partial class TournamentDetailPage : ContentPage
    {
        readonly int _tournamentId;
        Tournament _tournament;
        Team _selectedTeam;
        Match _selectedMatch;

        public TournamentDetailPage(int tournamentId)
        {
            InitializeComponent();
            _tournamentId = tournamentId;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadDataAsync();
        }

        async Task LoadDataAsync()
        {
            _tournament = await App.Database.GetByIdAsync<Tournament>(_tournamentId);

            PageTitleLabel.Text = _tournament.Name;

            var links = await App.Database.GetAllAsync<TournamentTeam>();
            var teamIds = links.Where(l => l.TournamentId == _tournamentId)
                               .Select(l => l.TeamId)
                               .ToHashSet();



            var allTeams = await App.Database.GetAllAsync<Team>();
            var teamsIn = allTeams.Where(t => teamIds.Contains(t.Id)).ToList();
            TeamsView.ItemsSource = teamsIn;

            ResetTeamDetail();
            _selectedTeam = null;
            _selectedMatch = null;

           

            EditTeamButton.IsEnabled = false;
            RemoveTeamButton.IsEnabled = false;
            RemoveMatchButton.IsEnabled = false;

            var allMatches = await App.Database.GetAllAsync<Match>();
            var teams = await App.Database.GetAllAsync<Team>(); // Get all teams once

            var matchesIn = allMatches.Where(m => m.TournamentId == _tournamentId)
                                    .OrderBy(m => m.ScheduleAt)
                                    .ToList();

            foreach (var match in matchesIn)
            {
                match.HomeTeam = teams.FirstOrDefault(t => t.Id == match.HomeTeamId);
                match.AwayTeam = teams.FirstOrDefault(t => t.Id == match.AwayTeamId);

                Console.WriteLine($"Match: {match.Id}, Teams: {match.HomeTeam?.Name} vs {match.AwayTeam?.Name}, Score: {match.ScoreText}");
            }

            MatchesView.ItemsSource = matchesIn;
        }


        void OnTeamSelected(object sender, SelectionChangedEventArgs e)
        {
            _selectedTeam = e.CurrentSelection.FirstOrDefault() as Team;

            bool hasTeamSelection = _selectedTeam != null;
            EditTeamButton.IsEnabled = hasTeamSelection;
            RemoveTeamButton.IsEnabled = hasTeamSelection;

            if (_selectedTeam != null)
            {
                TeamNameLabel.Text = _selectedTeam.Name;
                TeamCountryLabel.Text = _selectedTeam.Country;
                TeamLogoLabel.Text = _selectedTeam.LogoPath;
            }
            else
            {
                ResetTeamDetail();
            }
        }

        void OnMatchSelected(object sender, SelectionChangedEventArgs e)
        {
            _selectedMatch = e.CurrentSelection.FirstOrDefault() as Match;

            RemoveMatchButton.IsEnabled = _selectedMatch != null;
        }

        void ResetTeamDetail()
        {
            TeamNameLabel.Text = "(ûiadny tÌm)";
            TeamCountryLabel.Text = "";
            TeamLogoLabel.Text = "";
        }

        async void OnAddTeamClicked(object sender, EventArgs e)
            => await Navigation.PushAsync(new TeamEditPage(_tournamentId));

        async void OnRemoveTeamClicked(object sender, EventArgs e)
        {
            if (_selectedTeam == null) return;

            bool ok = await DisplayAlert(
                "PotvrÔte",
                $"Odstr·niù tÌm {_selectedTeam.Name}?",
                "¡no", "Nie");
            if (!ok) return;

            var link = (await App.Database.GetAllAsync<TournamentTeam>())
                       .FirstOrDefault(l =>
                            l.TournamentId == _tournamentId &&
                            l.TeamId == _selectedTeam.Id);
            if (link != null)
                await App.Database.DeleteAsync(link);

            await LoadDataAsync();
        }

        async void OnAddMatchClicked(object sender, EventArgs e)
            => await Navigation.PushAsync(new MatchEditPage(_tournamentId));

        async void OnRemoveMatchClicked(object sender, EventArgs e)
        {
            if (_selectedMatch == null) return;

            bool ok = await DisplayAlert(
                "PotvrÔte",
                $"Odstr·niù z·pas {_selectedMatch.ScheduleAt:dd.MM.yyyy}?",
                "¡no", "Nie");
            if (!ok) return;

            await App.Database.DeleteAsync(_selectedMatch);
            await LoadDataAsync();
        }

        async void OnEditTeamClicked(object sender, EventArgs e)
        {
            if (_selectedTeam != null)
            {
                await Navigation.PushAsync(new TeamEditPage(teamId: _selectedTeam.Id));
            }
        }
    }
}