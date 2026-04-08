using System;
using System.Linq;
using System.Threading.Tasks;
using HandballTournamentApp.Models;
using Microsoft.Maui.Controls;

namespace HandballTournamentApp.Views;

public partial class TeamDetailPage : ContentPage
{
    readonly int _teamId;
    Team _team;

    public TeamDetailPage(int teamId)
    {
        InitializeComponent();
        _teamId = teamId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDetailAsync();
    }

    async Task LoadDetailAsync()
    {
        // Naèítanie tímu
        _team = await App.Database.GetByIdAsync<Team>(_teamId);
        if (_team == null)
        {
            await DisplayAlert("Error", "Team not found", "OK");
            await Navigation.PopAsync();
            return;
        }

        NameLabel.Text = _team.Name;
        CountryLabel.Text = _team.Country;
        PlayersView.ItemsSource = _team.Players;
    }

    async void OnEditClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new TeamEditPage(teamId: _team.Id));

    async void OnBackClicked(object sender, EventArgs e)
        => await Navigation.PopAsync();
}
