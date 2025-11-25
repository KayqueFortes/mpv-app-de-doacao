using MvpApp.Views;

namespace MvpApp.Views;


public partial class InstituicoesPage : ContentPage
{
    public InstituicoesPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await App.Database.SeedInstituicoesAsync();

        instituicoesList.ItemsSource = await App.Database.GetInstituicoesAsync();
    }

    private async void OnSelecionado(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Models.Instituicao inst)
        {
            await Navigation.PushAsync(new InstituicaoDetalhadaPage(inst));
        }

        ((CollectionView)sender).SelectedItem = null;
    }
}

