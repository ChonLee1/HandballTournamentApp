using Microsoft.Maui.Controls;

namespace HandballTournamentApp.Views;

public partial class CreateEntityPage : ContentPage
{
    public CreateEntityPage()
    {
        InitializeComponent();
    }

    async void OnNewTournament(object sender, EventArgs e)
        => await Navigation.PushAsync(new TournamentEditPage());

    async void OnNewTeam(object sender, EventArgs e)
        => await Navigation.PushAsync(new TeamEditPage());
}
