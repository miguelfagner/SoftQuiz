using SoftQuiz.Data;

namespace SoftQuiz
{
    public partial class App : Application
    {
        public static AppDbContext Db { get; private set; }

        public App()
        {
            SQLitePCL.Batteries.Init(); // <-- Adicione esta linha antes de tudo

            InitializeComponent();
            //MainPage = new AppShell();
            MainPage = new NavigationPage(new AppShell());
            Db = new AppDbContext();
        }
    }
}
