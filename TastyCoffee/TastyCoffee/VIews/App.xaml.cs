using TastyCoffee.Models;
using TastyCoffee.Services;
using Xamarin.Forms;

namespace TastyCoffee.Views
{
    public partial class App : Application
    {
        /// <summary>
        /// Глобальный доступ к базе данных
        /// </summary>
        public static DatabaseService Database { get; private set; }

        /// <summary>
        /// Текущий пользователь
        /// </summary>
        public static User CurrentUser { get; set; }

        public App(string databasePath)
        {
            InitializeComponent();

            Database = new DatabaseService(databasePath);

            MainPage = new NavigationPage(new MainPage());
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
