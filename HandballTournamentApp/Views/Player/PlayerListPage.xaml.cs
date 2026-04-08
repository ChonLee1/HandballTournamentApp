using System;
using System.Linq;
using System.Threading.Tasks;
using HandballTournamentApp.Models;
using Microsoft.Maui.Controls;

namespace HandballTournamentApp.Views;

public partial class PlayerListPage : ContentPage
{
    private Player _selectedPlayer;

    public PlayerListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadPlayersAsync();
    }

    async Task LoadPlayersAsync()
    {
        try
        {
            var all = await App.Database.GetAllAsync<Player>();
            PlayersView.ItemsSource = all;
            _selectedPlayer = null;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Could not load players:\n{ex.Message}", "OK");
        }
    }

    void OnRefreshClicked(object sender, EventArgs e)
        => _ = LoadPlayersAsync();

    async void OnAddClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new PlayerEditPage());

    void OnPlayerSelected(object sender, SelectionChangedEventArgs e)
    {
        _selectedPlayer = e.CurrentSelection.FirstOrDefault() as Player;
    }

    async void OnViewDetailsClicked(object sender, EventArgs e)
    {
        if (_selectedPlayer != null)
        {
            await Navigation.PushAsync(new PlayerDetailPage(_selectedPlayer.Id));
            PlayersView.SelectedItem = null;
        }
    }

    async void OnEditSelectedClicked(object sender, EventArgs e)
    {
        if (_selectedPlayer != null)
        {
            await Navigation.PushAsync(new PlayerEditPage(_selectedPlayer.Id));
            PlayersView.SelectedItem = null;
        }
    }

    async void OnDeleteSelectedClicked(object sender, EventArgs e)
    {
        if (_selectedPlayer != null)
        {
            bool confirm = await DisplayAlert(
                "Confirm Delete",
                $"Are you sure you want to delete {_selectedPlayer.Name}?",
                "Yes", "No");

            if (confirm)
            {
                try
                {
                    await App.Database.DeleteAsync<Player>(_selectedPlayer);
                    await LoadPlayersAsync();
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", $"Could not delete player:\n{ex.Message}", "OK");
                }
            }

            PlayersView.SelectedItem = null;
        }
    }
}