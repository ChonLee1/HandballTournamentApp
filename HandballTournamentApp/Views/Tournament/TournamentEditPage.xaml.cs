using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using HandballTournamentApp.Models;
using Microsoft.Maui.Controls;

namespace HandballTournamentApp.Views
{
    public partial class TournamentEditPage : ContentPage
    {
        readonly int? _tournamentId;
        Tournament _tournament = new Tournament();
        List<Team> _allTeams = new List<Team>();

        public TournamentEditPage(int? tournamentId = null)
        {
            InitializeComponent();      
            _tournamentId = tournamentId;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            _allTeams = await App.Database.GetAllAsync<Team>();
            TeamsCollectionView.ItemsSource = _allTeams;

            if (_tournamentId.HasValue)
            {
                _tournament = await App.Database
                    .GetByIdAsync<Tournament>(_tournamentId.Value)
                    ?? new Tournament();

                NameEntry.Text = _tournament.Name;
                FormatEntry.Text = _tournament.Format;

                var links = await App.Database.GetAllAsync<TournamentTeam>();
                var teamIds = links
                    .Where(x => x.TournamentId == _tournament.Id)
                    .Select(x => x.TeamId)
                    .ToHashSet();

                foreach (var t in _allTeams.Where(t => teamIds.Contains(t.Id)))
                    TeamsCollectionView.SelectedItems.Add(t);
            }
        }

        //pouzita Ai v tejto metode
        async void OnSaveClicked(object sender, EventArgs e)
        {
            _tournament.Name = NameEntry.Text?.Trim() ?? "";
            _tournament.Format = FormatEntry.Text?.Trim() ?? "";

            await App.Database.InsertOrUpdateAsync(_tournament);

            if (_tournamentId.HasValue)
            {
                var selectedIds = TeamsCollectionView
                    .SelectedItems
                    .Cast<Team>()
                    .Select(t => t.Id);

                await App.Database.RunInTransactionAsync(async conn =>
                {

                    await App.Database.InsertOrUpdateAsync(_tournament);


                    var oldLinks = (await App.Database.GetAllAsync<TournamentTeam>())
                        .Where(x => x.TournamentId == _tournament.Id)
                        .ToList();

                    foreach (var link in oldLinks)
                        await App.Database.DeleteAsync(link);

                    foreach (var tid in selectedIds)
                        await App.Database.InsertOrUpdateAsync(new TournamentTeam
                        {
                            TournamentId = _tournament.Id,
                            TeamId = tid
                        });
                });
            }

            await Navigation.PopAsync();
        }

        async void OnCancelClicked(object sender, EventArgs e)
            => await Navigation.PopAsync();
    }
}
