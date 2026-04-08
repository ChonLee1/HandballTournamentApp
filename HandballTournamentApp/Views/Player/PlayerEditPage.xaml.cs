using System;
using System.Linq;
using System.Threading.Tasks;
using HandballTournamentApp.Models;
using Microsoft.Maui.Controls;

namespace HandballTournamentApp.Views;

public partial class PlayerEditPage : ContentPage
{
    readonly int? _playerId;
    readonly int? _teamId;
    Player _player = new();
    Team[] _teams = Array.Empty<Team>();

    public PlayerEditPage(int? playerId = null, int? teamId = null)
    {
        InitializeComponent();
        _playerId = playerId;
        _teamId = teamId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTeamsAsync();

        if (_playerId.HasValue)
        {
            await LoadPlayerAsync();
        }
        else if (_teamId.HasValue)
        {
            var idx = Array.FindIndex(_teams, t => t.Id == _teamId.Value);
            if (idx >= 0)
            {
                TeamPicker.SelectedIndex = idx;
                _player.TeamId = _teamId.Value;
            }
        }
    }

    async Task LoadTeamsAsync()
    {
        _teams = (await App.Database.GetAllAsync<Team>()).ToArray();
        TeamPicker.ItemsSource = _teams.Select(t => t.Name).ToList();
    }

    async Task LoadPlayerAsync()
    {
        _player = await App.Database.GetByIdAsync<Player>(_playerId.Value)
                  ?? new Player();

        NameEntry.Text = _player.Name;
        PositionEntry.Text = _player.Position;
        PhotoEntry.Text = _player.PhotoPath;

        var idx = Array.FindIndex(_teams, t => t.Id == _player.TeamId);
        if (idx >= 0) TeamPicker.SelectedIndex = idx;
    }

    async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            await DisplayAlert("Error", "Name is required", "OK");
            return;
        }

        _player.Name = NameEntry.Text.Trim();
        _player.Position = PositionEntry.Text?.Trim() ?? "";
        _player.PhotoPath = PhotoEntry.Text?.Trim() ?? "";

        if (TeamPicker.SelectedIndex >= 0)
            _player.TeamId = _teams[TeamPicker.SelectedIndex].Id;

        try
        {
            await App.Database.InsertOrUpdateAsync(_player);
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Save failed:\n{ex.Message}", "OK");
        }
    }

    async void OnCancelClicked(object sender, EventArgs e)
        => await Navigation.PopAsync();
}
