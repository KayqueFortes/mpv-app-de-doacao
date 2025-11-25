using SQLite;
using MvpApp.Models;

namespace MvpApp.Data;

public class DatabaseService
{
    readonly SQLiteAsyncConnection _db;

    public DatabaseService(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);

        _db.CreateTableAsync<Usuario>().Wait();
        _db.CreateTableAsync<Instituicao>().Wait();
    }

    public async Task SeedInstituicoesAsync()
    {
        var count = await _db.Table<Instituicao>().CountAsync();
        if (count > 0)
            return; // já existe, então não recria

        var instituicoes = new List<Instituicao>
        {
            new Instituicao
            {
                Nome = "Casa Esperança",
                Descricao =
                    "A Casa Esperança é uma instituição dedicada ao cuidado, acolhimento e proteção de idosos, " +
                    "oferecendo alimentação, moradia, atividades recreativas e acompanhamento especializado.\n\n" +
                    "Com o apoio de doadores, a instituição garante um ambiente seguro e acolhedor.",
                Imagem = "lar_dos_idosos.jpg"
            },

            new Instituicao
            {
                Nome = "Lar dos Idosos São Pio",
                Descricao =
                    "O Lar São Pio acolhe idosos em situação de vulnerabilidade, oferecendo cuidados essenciais " +
                    "como higiene, refeições, medicamentos e atividades sociais que promovem bem-estar.",
                Imagem = "casa_de_idosos.png"
            },

            new Instituicao
            {
                Nome = "Abrigo Vida Nova",
                Descricao =
                    "O Abrigo Vida Nova apoia idosos sem família ou em situação de abandono, garantindo moradia digna, " +
                    "atendimento humanizado e cuidados diários feitos com amor por voluntários e profissionais.",
                Imagem = "sem_tetos.jpg"
            }
        };

        await _db.InsertAllAsync(instituicoes);
    }

    // Usuários
    public Task<int> SalvarUsuarioAsync(Usuario u) =>
        _db.InsertAsync(u);

    public Task<Usuario?> LoginAsync(string email, string senha) =>
        _db.Table<Usuario>().FirstOrDefaultAsync(u => u.Email == email && u.Senha == senha);

    // Instituições
    public Task<List<Instituicao>> GetInstituicoesAsync() =>
        _db.Table<Instituicao>().ToListAsync();
}
