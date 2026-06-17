using System.Threading.Tasks;
using System.Windows.Input;
using TastyCoffee.Views;
using Xamarin.Forms;

namespace TastyCoffee.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private string _firstName;
        private string _lastName;
        private string _email;
        private string _phone;
        private string _address;
        private string _role;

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

        public string Address
        {
            get => _address;
            set
            {
                _address = value;
                OnPropertyChanged();
            }
        }

        public string Role
        {
            get => _role;
            set
            {
                _role = value;
                OnPropertyChanged();
            }
        }

        public ICommand EditProfileCommand { get; }
        public ICommand OpenOrdersCommand { get; }
        public ICommand LogoutCommand { get; }

        public ProfileViewModel()
        {
            LoadUser();

            EditProfileCommand =
                new Command(async () =>
                    await EditProfileAsync());

            OpenOrdersCommand =
                new Command(async () =>
                    await OpenOrdersAsync());

            LogoutCommand =
                new Command(async () =>
                    await LogoutAsync());
        }

        private void LoadUser()
        {
            var user = App.CurrentUser;

            if (user == null)
                return;

            FirstName = user.FirstName;
            LastName = user.LastName;
            Email = user.Email;
            Phone = user.Phone;
            Address = user.Address;
            Role = user.Role.ToString();
        }

        private async Task EditProfileAsync()
        {
            await Application.Current.MainPage.DisplayAlert(
                "Информация",
                "Страница редактирования профиля пока не реализована.",
                "OK");
        }

        private async Task OpenOrdersAsync()
        {
            await Application.Current.MainPage.DisplayAlert(
                "Информация",
                "История заказов пока не реализована.",
                "OK");
        }

        private async Task LogoutAsync()
        {
            bool answer =
                await Application.Current.MainPage.DisplayAlert(
                    "Выход",
                    "Выйти из аккаунта?",
                    "Да",
                    "Нет");

            if (!answer)
                return;

            App.CurrentUser = null;

            Application.Current.MainPage =
                new NavigationPage(new MainTabsPage())
                {
                    BarBackgroundColor = Color.White,
                    BarTextColor = Color.Black
                };
        }
    }
}
