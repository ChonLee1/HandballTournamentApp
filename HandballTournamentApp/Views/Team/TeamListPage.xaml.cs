using HandballTournamentApp.Models;
using HandballTournamentApp.Views;
using Microsoft.Maui.Controls;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HandballTournamentApp.Views;

public partial class TeamListPage : ContentPage
{
    public TeamListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTeamsAsync();
    }

    async Task LoadTeamsAsync()
    {
        try
        {
            var all = await App.Database.GetAllAsync<Team>();
            TeamsView.ItemsSource = all;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    void OnRefreshClicked(object sender, EventArgs e)
        => _ = LoadTeamsAsync();

    async void OnAddClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new TeamEditPage());

    void OnTeamSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        bool hasSelection = TeamsView.SelectedItem != null;
        EditButton.IsEnabled = hasSelection;
        DeleteButton.IsEnabled = hasSelection;
    }

    async void OnEditClicked(object sender, EventArgs e)
    {
        if (TeamsView.SelectedItem is Team team)
        {
            await Navigation.PushAsync(new TeamDetailPage(team.Id));
        }
    }

    async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (TeamsView.SelectedItem is Team team)
        {
            await DeleteTeamAsync(team);

            TeamsView.SelectedItem = null;
        }
    }

    private async Task DeleteTeamAsync(Team team)
    {
        bool confirm = await DisplayAlert(
            "Confirm Deletion",
            $"Are you sure you want to delete the team '{team.Name}'?",
            "Yes",
            "No");

        if (confirm)
        {
            try
            {
                await App.Database.DeleteAsync<Team>(team);
                await LoadTeamsAsync();
                await DisplayAlert("Success", "Team deleted successfully", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to delete team: {ex.Message}", "OK");
            }
        }
    }
}