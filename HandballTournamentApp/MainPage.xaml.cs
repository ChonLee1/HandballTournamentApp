using Microsoft.Maui.Controls;

namespace HandballTournamentApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        // Tento príklad len ukazuje, že môžeš navigovať do Shell routy
        public Command GoToTournamentsCommand => new Command(async () =>
        {
            await Shell.Current.GoToAsync("TournamentListPage");
        });
    }
}
