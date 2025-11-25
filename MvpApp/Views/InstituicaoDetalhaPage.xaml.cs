using MvpApp.Models;

namespace MvpApp.Views;

public partial class InstituicaoDetalhadaPage : ContentPage
{
    Instituicao _inst;

    public InstituicaoDetalhadaPage(Instituicao inst)
    {
        InitializeComponent();
        _inst = inst;

        nomeLabel.Text = inst.Nome;
        descricaoLabel.Text = inst.Descricao;
        imagemInstituicao.Source = inst.Imagem; 
    }

    private async void OnDoarClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DoacaoPage(_inst));
    }
}

