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
        private bool _isPasswordHidden = true;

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

        public bool IsPasswordHidden
        {
            get => _isPasswordHidden;
            set
            {
                _isPasswordHidden = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PasswordVisibilityIcon));
            }
        }

        public string PasswordVisibilityIcon =>
            IsPasswordHidden ? "eye_off.png" : "eye.png";

        public ICommand LoginCommand { get; }

        public ICommand TogglePasswordVisibilityCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new Command(async () =>
            {
                await LoginAsync();
            });

            TogglePasswordVisibilityCommand = new Command(() =>
            {
                IsPasswordHidden = !IsPasswordHidden;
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
                new NavigationPage(new MainTabsPage())
                {
                    BarBackgroundColor = Color.White,
                    BarTextColor = Color.Black
                };
        }

    }
}
