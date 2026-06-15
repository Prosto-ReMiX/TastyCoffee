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
        /// Глобальный доступ к Web API.
        /// </summary>
        public static ApiService Api { get; private set; }

        /// <summary>
        /// Текущий пользователь
        /// </summary>
        public static User CurrentUser { get; set; }

        public App(string databasePath)
        {
            InitializeComponent();

            Database = new DatabaseService(databasePath);
            Api = new ApiService(
                "http://127.0.0.1:5194/",
                "http://10.0.2.2:5194/");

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
