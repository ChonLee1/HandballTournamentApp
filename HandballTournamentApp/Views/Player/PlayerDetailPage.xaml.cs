using System;
using System.Threading.Tasks;
using HandballTournamentApp.Models;
using Microsoft.Maui.Controls;

namespace HandballTournamentApp.Views;

public partial class PlayerDetailPage : ContentPage
{
    readonly int _playerId;
    Player? _player;

    public PlayerDetailPage(int playerId)
    {
        InitializeComponent();
        _playerId = playerId;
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
            _player = await App.Database.GetByIdAsync<Player>(_playerId);
            if (_player == null)
            {
                await DisplayAlert("Error", "Player not found", "OK");
                await Navigation.PopAsync();
                return;
            }

            PhotoImage.Source = _player.PhotoPath;
            NameLabel.Text = _player.Name;
            PositionLabel.Text = _player.Position;
            TeamLabel.Text = _player.TeamId.ToString();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Could not load detail:\n{ex.Message}", "OK");
        }
    }

    async void OnEditClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new PlayerEditPage(_playerId));

    async void OnBackClicked(object sender, EventArgs e)
        => await Navigation.PopAsync();
}
