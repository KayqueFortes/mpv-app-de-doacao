using MvpApp.Models;

namespace MvpApp.Views;

public partial class CadastroPage : ContentPage
{
    public CadastroPage()
    {
        InitializeComponent();
    }

    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(emailEntry.Text) ||
            string.IsNullOrWhiteSpace(senhaEntry.Text) ||
            string.IsNullOrWhiteSpace(confirmarEntry.Text))
        {
            await DisplayAlert("Erro", "Preencha todos os campos.", "OK");
            return;
        }

        if (senhaEntry.Text != confirmarEntry.Text)
        {
            await DisplayAlert("Erro", "As senhas não coincidem.", "OK");
            return;
        }

        var user = new Usuario
        {
            Email = emailEntry.Text.Trim(),
            Senha = senhaEntry.Text.Trim()
        };

        await App.Database.SalvarUsuarioAsync(user);

        await DisplayAlert("Sucesso", "Usuário cadastrado!", "OK");

        // Voltar para login
        await Navigation.PopAsync();
    }

    private async void OnLoginTapped(object sender, TappedEventArgs e)
    {
        await Navigation.PopAsync();
    }
}
