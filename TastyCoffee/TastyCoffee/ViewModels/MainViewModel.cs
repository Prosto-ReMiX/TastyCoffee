using System.Windows.Input;
using Xamarin.Forms;
using TastyCoffee.Views;

namespace TastyCoffee.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public ICommand OpenLoginCommand { get; }
        public ICommand OpenRegisterCommand { get; }
        public ICommand OpenGuestCommand { get; }
        public ICommand OpenHelpCommand { get; }

        public MainViewModel()
        {
            OpenLoginCommand = new Command(async () =>
            {
                await Application.Current.MainPage.Navigation
                    .PushAsync(new LoginPage());
            });

            OpenRegisterCommand = new Command(async () =>
            {
                await Application.Current.MainPage.Navigation
                    .PushAsync(new RegisterPage());
            });

            OpenHelpCommand = new Command(async () =>
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Справка",
                    "Мобильный клиент TastyCoffee.\nВерсия 1.0",
                    "OK");
            });

            OpenGuestCommand = new Command(async () =>
            {
                Application.Current.MainPage =
                    new NavigationPage(
                        new MainTabsPage());
            });
        }
    }
}