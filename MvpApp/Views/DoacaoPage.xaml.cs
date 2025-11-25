using MvpApp.Models;
using QRCoder;           // se for usar QRCoder para gerar PNG
using System.IO;
using System.Threading.Tasks;

namespace MvpApp.Views;

public partial class DoacaoPage : ContentPage
{
    private readonly Instituicao _inst;

    public DoacaoPage(Instituicao inst)
    {
        InitializeComponent();
        _inst = inst ?? throw new ArgumentNullException(nameof(inst));

        // Mostrar nome da instituição no topo
        tituloLabel.Text = _inst.Nome;
    }

    private async void OnGerarQrClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(valorEntry.Text))
        {
            await DisplayAlert("Erro", "Digite um valor válido.", "OK");
            return;
        }

        // Normaliza o valor (substitui vírgula por ponto)
        var valor = valorEntry.Text.Trim().Replace(',', '.');

        // Conteúdo simples do QR (você pode substituir por payload PIX real)
        var conteudo = $"Doação para {_inst.Nome} - Valor R$ {valor}";

        // --- GERA IMAGEM DO QR (usando QRCoder) ---
        try
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(conteudo, QRCodeGenerator.ECCLevel.Q);
            using var qrPng = new PngByteQRCode(data);
            byte[] bytes = qrPng.GetGraphic(20);

            // Converter bytes para ImageSource e exibir
            qrImage.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", "Falha ao gerar QR: " + ex.Message, "OK");
        }
    }
}
