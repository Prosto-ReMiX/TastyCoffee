using System.Threading.Tasks;
using System.Windows.Input;
using TastyCoffee.Views;
using Xamarin.Forms;

namespace TastyCoffee.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private const int OrdersForFivePercent = 5;
        private const int OrdersForTenPercent = 10;
        private const int OrdersForFifteenPercent = 20;

        private string _firstName;
        private string _lastName;
        private string _email;
        private string _phone;
        private string _address;
        private int _ordersCount;

        public string FirstName
        {
            get => _firstName;
            set
            {
                _firstName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FullName));
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                _lastName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FullName));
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

        public int OrdersCount
        {
            get => _ordersCount;
            private set
            {
                _ordersCount = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(OrdersText));
                OnPropertyChanged(nameof(DiscountPercent));
                OnPropertyChanged(nameof(DiscountText));
            }
        }

        public int DiscountPercent
        {
            get
            {
                if (OrdersCount >= OrdersForFifteenPercent)
                    return 15;

                if (OrdersCount >= OrdersForTenPercent)
                    return 10;

                if (OrdersCount >= OrdersForFivePercent)
                    return 5;

                return 0;
            }
        }

        public string DiscountText => $"{DiscountPercent}%";

        public string OrdersText => $"ЗАКАЗЫ {OrdersCount}";

        public string FullName
        {
            get
            {
                string name = $"{FirstName} {LastName}".Trim();
                return string.IsNullOrWhiteSpace(name)
                    ? "ПОЛЬЗОВАТЕЛЬ"
                    : name.ToUpperInvariant();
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
                    await Application.Current.MainPage.Navigation
                        .PushAsync(new ProfileEditPage()));

            OpenOrdersCommand =
                new Command(async () =>
                    await Application.Current.MainPage.Navigation
                        .PushAsync(new OrdersHistoryPage()));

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
            OrdersCount = user.OrdersCount;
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

            App.Api.Logout();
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
