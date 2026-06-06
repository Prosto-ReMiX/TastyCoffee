using System.Threading.Tasks;
using System.Windows.Input;
using TastyCoffee.Models;
using TastyCoffee.Services;
using TastyCoffee.Views;
using Xamarin.Forms;

namespace TastyCoffee.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private string _firstName;
        private string _lastName;
        private string _email;
        private string _phone;
        private string _password;
        private string _confirmPassword;

        public string FirstName
        {
            get => _firstName;
            set
            {
                _firstName = value;
                OnPropertyChanged();
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                _lastName = value;
                OnPropertyChanged();
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                _phone = value;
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

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                _confirmPassword = value;
                OnPropertyChanged();
            }
        }

        public ICommand RegisterCommand { get; }

        public RegisterViewModel()
        {
            RegisterCommand = new Command(async () =>
            {
                await RegisterAsync();
            });
        }

        private async Task RegisterAsync()
        {
            if (string.IsNullOrWhiteSpace(FirstName))
            {
                await ShowError("Введите имя");
                return;
            }

            if (string.IsNullOrWhiteSpace(LastName))
            {
                await ShowError("Введите фамилию");
                return;
            }

            if (!ValidationService.IsValidEmail(Email))
            {
                await ShowError("Некорректный Email");
                return;
            }

            if (string.IsNullOrWhiteSpace(Phone))
            {
                await ShowError("Введите телефон");
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                await ShowError("Введите пароль");
                return;
            }

            if (Password.Length < 8)
            {
                await ShowError(
                    "Пароль должен содержать минимум 8 символов");

                return;
            }

            if (Password != ConfirmPassword)
            {
                await ShowError(
                    "Пароли не совпадают");

                return;
            }

            bool exists =
                await App.Database.UserExistsAsync(Email);

            if (exists)
            {
                await ShowError(
                    "Пользователь уже существует");

                return;
            }

            User user = new User
            {
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                Phone = Phone,
                Password = PasswordService.HashPassword(Password),
                Role = UserRole.User
            };

            bool result =
                await App.Database.RegisterUserAsync(user);

            if (!result)
            {
                await ShowError(
                    "Ошибка регистрации");

                return;
            }

            await Application.Current.MainPage.DisplayAlert(
                "Успех",
                "Регистрация выполнена",
                "OK");

            await Application.Current.MainPage.Navigation
                .PopAsync();
        }

        private async Task ShowError(string message)
        {
            await Application.Current.MainPage.DisplayAlert(
                "Ошибка",
                message,
                "OK");
        }
    }
}