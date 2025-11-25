using SQLite;

namespace MvpApp.Models;

public class Instituicao
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Descricao { get; set; }
    public string Imagem { get; set; }   
}
