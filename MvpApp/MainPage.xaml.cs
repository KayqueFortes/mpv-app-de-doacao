using MvpApp.Models;
using MvpApp.Views;

namespace MvpApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnEntrarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(emailEntry.Text) ||
            string.IsNullOrWhiteSpace(senhaEntry.Text))
        {
            await DisplayAlert("Erro", "Preencha todos os campos!", "OK");
            return;
        }

        var user = await App.Database.LoginAsync(emailEntry.Text, senhaEntry.Text);

        if (user != null)
        {
            await Navigation.PushAsync(new InstituicoesPage());
        }
        else
        {
            await DisplayAlert("Erro", "Usuário ou senha incorretos", "OK");
        }
    }

    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CadastroPage());
    }
}

