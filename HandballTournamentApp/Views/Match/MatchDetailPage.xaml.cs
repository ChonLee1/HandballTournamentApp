using System;
using System.Threading.Tasks;
using HandballTournamentApp.Models;
using Microsoft.Maui.Controls;

namespace HandballTournamentApp.Views;

public partial class MatchDetailPage : ContentPage
{
    readonly int _matchId;
    Match _match;

    public MatchDetailPage(int matchId)
    {
        InitializeComponent();
        _matchId = matchId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDetailAsync();
    }

    async Task LoadDetailAsync()
    {
        try
        {
            _match = await App.Database.GetByIdAsync<Match>(_matchId);
            if (_match == null)
            {
                await DisplayAlert("Error", "Match not found", "OK");
                await Navigation.PopAsync();
                return;
            }

            var home = await App.Database.GetByIdAsync<Team>(_match.HomeTeamId);
            var away = await App.Database.GetByIdAsync<Team>(_match.AwayTeamId);

            DateLabel.Text = _match.ScheduleAt.ToString("g");
            HomeTeamLabel.Text = home?.Name ?? "—";
            AwayTeamLabel.Text = away?.Name ?? "—";
            ScoreLabel.Text = _match.ScoreText;
            StatusLabel.Text = _match.Status.ToString();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    async void OnEditClicked(object s, EventArgs e)
        => await Navigation.PushAsync(new MatchEditPage(_matchId));

    async void OnBackClicked(object s, EventArgs e)
        => await Navigation.PopAsync();
}
