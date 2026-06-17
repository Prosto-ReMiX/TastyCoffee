using TastyCoffee.Models;
using TastyCoffee.Services;
using Xamarin.Forms;

namespace TastyCoffee.Views
{
    public partial class App : Application
    {
        /// <summary>
        /// Глобальный доступ к Web API.
        /// </summary>
        public static ApiService Api { get; private set; }

        /// <summary>
        /// Проверка доступности сети и API.
        /// </summary>
        public static ConnectivityService Connectivity { get; private set; }

        /// <summary>
        /// Текущий пользователь
        /// </summary>
        public static User CurrentUser { get; set; }

        public App()
        {
            InitializeComponent();

            Api = new ApiService(
                "http://127.0.0.1:5194/",
                "http://10.0.2.2:5194/");
            Connectivity = new ConnectivityService();

            MainPage = new NavigationPage(new MainTabsPage())
            {
                BarBackgroundColor = Color.White,
                BarTextColor = Color.Black
            };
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
