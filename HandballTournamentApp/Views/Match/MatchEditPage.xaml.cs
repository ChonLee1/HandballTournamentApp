using System;
using System.Linq;
using System.Threading.Tasks;
using HandballTournamentApp.Models;
using Microsoft.Maui.Controls;

namespace HandballTournamentApp.Views;

public partial class MatchEditPage : ContentPage
{
    readonly int? _matchId;
    Match _match = new();
    Team[] _teams = Array.Empty<Team>();
    string[] _statuses = Enum.GetNames(typeof(MatchStatus));

    public MatchEditPage(int? matchId = null)
    {
        InitializeComponent();
        _matchId = matchId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        StatusPicker.ItemsSource = _statuses;

        _teams = (await App.Database.GetAllAsync<Team>()).ToArray();
        HomePicker.ItemsSource = _teams.Select(t => t.Name).ToList();
        AwayPicker.ItemsSource = _teams.Select(t => t.Name).ToList();

        if (_matchId.HasValue)
            await LoadMatchAsync();
    }

    async Task LoadMatchAsync()
    {
        if (!_matchId.HasValue)
            return;
        _match = await App.Database.GetByIdAsync<Match>(_matchId.Value)
                 ?? new Match();

        DatePicker.Date = _match.ScheduleAt.Date;
        TimePicker.Time = _match.ScheduleAt.TimeOfDay;

        HomePicker.SelectedIndex = Array.FindIndex(_teams, t => t.Id == _match.HomeTeamId);
        AwayPicker.SelectedIndex = Array.FindIndex(_teams, t => t.Id == _match.AwayTeamId);

        HomeScoreEntry.Text = _match.HomeTeamScore.ToString();
        AwayScoreEntry.Text = _match.AwayTeamScore.ToString();

        StatusPicker.SelectedIndex = Array.IndexOf(_statuses, _match.Status.ToString());
    }

    async void OnSaveClicked(object s, EventArgs e)
    {
        if (HomePicker.SelectedIndex < 0 || AwayPicker.SelectedIndex < 0)
        {
            await DisplayAlert("Error", "Select both teams", "OK");
            return;
        }

        if (HomePicker.SelectedIndex >= 0 && AwayPicker.SelectedIndex >= 0 &&
        HomePicker.SelectedIndex == AwayPicker.SelectedIndex)
        {
            await DisplayAlert("Error","Home and away teams must be different", "OK");
            return;
        }

        if (!int.TryParse(HomeScoreEntry.Text, out var homeScore) || homeScore < 0)
        {
            await DisplayAlert("Error", "Home team score must be a non-negative number", "OK");
            return;
        }

        if (!int.TryParse(AwayScoreEntry.Text, out var awayScore) || awayScore < 0)
        {
            await DisplayAlert("Error", "Away team score must be a non-negative number", "OK");
            return;
        }

        var dt = DatePicker.Date + TimePicker.Time;

        _match.ScheduleAt = dt;
        _match.HomeTeamId = _teams[HomePicker.SelectedIndex].Id;
        _match.AwayTeamId = _teams[AwayPicker.SelectedIndex].Id;
        _match.HomeTeamScore = int.TryParse(HomeScoreEntry.Text, out var hs) ? hs : 0;
        _match.AwayTeamScore = int.TryParse(AwayScoreEntry.Text, out var as_) ? as_ : 0;
        _match.Status = Enum.Parse<MatchStatus>(_statuses[StatusPicker.SelectedIndex]);

        try
        {
            await App.Database.InsertOrUpdateAsync(_match);
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Save failed:\n{ex.Message}", "OK");
        }
    }

    async void OnCancelClicked(object s, EventArgs e)
        => await Navigation.PopAsync();
}
