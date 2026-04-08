using HandballTournamentApp.Models;
using HandballTournamentApp.Views;
using Microsoft.Maui.Controls;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HandballTournamentApp.Views;

public partial class MatchListPage : ContentPage
{
    public MatchListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadMatchesAsync();
    }

    async Task LoadMatchesAsync()
    {
        try
        {
            var matches = await App.Database.GetAllAsync<Match>();
            var teams = await App.Database.GetAllAsync<Team>();

            foreach (var m in matches)
            {
                m.HomeTeam = teams.FirstOrDefault(t => t.Id == m.HomeTeamId);
                m.AwayTeam = teams.FirstOrDefault(t => t.Id == m.AwayTeamId);
            }

            MatchesView.ItemsSource = matches
                .OrderBy(m => m.ScheduleAt)
                .ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Could not load matches:\n{ex.Message}", "OK");
        }
    }

    void OnRefreshClicked(object sender, EventArgs e)
        => _ = LoadMatchesAsync();

    async void OnAddClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new MatchEditPage());

    async void OnMatchSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Match m)
        {
            await Navigation.PushAsync(new MatchDetailPage(m.Id));
            MatchesView.SelectedItem = null;
        }
    }
}
