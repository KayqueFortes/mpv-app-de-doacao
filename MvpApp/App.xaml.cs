using MvpApp.Data;

namespace MvpApp;

public partial class App : Application
{
    public static DatabaseService Database { get; private set; }

    public App()
    {
        InitializeComponent();

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "mvp.db3");


        Database = new DatabaseService(dbPath);

        // Seed: adiciona instituição automaticamente
        _ = Database.SeedInstituicoesAsync();

        MainPage = new NavigationPage(new MainPage()) {
         
                BarTextColor = Colors.White
            
        };
    }
}
