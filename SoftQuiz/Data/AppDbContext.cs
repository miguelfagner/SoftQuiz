using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite; // Add this using directive
using SoftQuiz.Models;


namespace SoftQuiz.Data;

public class AppDbContext : DbContext
{
    public string DbPath { get; }

    public DbSet<Player> Players => Set<Player>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<PlayerAnswer> PlayerAnswers => Set<PlayerAnswer>();

    public AppDbContext()
    {
        var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        DbPath = Path.Combine(folder, "softquiz.db");

        System.Diagnostics.Debug.WriteLine("Caminho do DB: " + DbPath); // <- adicione isso

        //#if DEBUG
        ////APAGAR o banco na inicialização (somente no modo DEBUG)
        //if (File.Exists(DbPath))
        //{
        //    File.Delete(DbPath);
        //    System.Diagnostics.Debug.WriteLine("Banco deletado para recriação.");
        //}
        //#endif

        Database.EnsureCreated();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");

}
