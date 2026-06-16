using System.Threading.Tasks;
using System.Windows.Input;
using TastyCoffee.Models;
using TastyCoffee.Views;
using Xamarin.Forms;

namespace TastyCoffee.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _email;
        private string _password;

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new Command(async () =>
            {
                await LoginAsync();
            });
        }

        private async Task LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Ошибка",
                    "Введите Email",
                    "OK");

                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Ошибка",
                    "Введите пароль",
                    "OK");

                return;
            }

            if (!await App.Connectivity.IsOnlineAsync())
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Ошибка",
                    "Нет подключения к интернету",
                    "OK");

                return;
            }

            User user;

            try
            {
                user = await App.Api.LoginAsync(Email, Password);
            }
            catch
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Ошибка",
                    "Неверный Email или пароль",
                    "OK");

                return;
            }

            if (user == null)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Ошибка",
                    "Неверный Email или пароль",
                    "OK");

                return;
            }

            App.CurrentUser = user;

            Application.Current.MainPage =
                new NavigationPage(
                    new MainTabsPage());
        }

    }
}
