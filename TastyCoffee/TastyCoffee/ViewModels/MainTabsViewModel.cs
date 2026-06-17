using TastyCoffee.Models;
using TastyCoffee.Views;

namespace TastyCoffee.ViewModels
{
    public class MainTabsViewModel : BaseViewModel
    {
        private bool _isGuest;
        private string _accountTitle;

        public bool IsGuest
        {
            get => _isGuest;
            set
            {
                _isGuest = value;
                OnPropertyChanged();
            }
        }

        public string AccountTitle
        {
            get => _accountTitle;
            set
            {
                _accountTitle = value;
                OnPropertyChanged();
            }
        }

        public MainTabsViewModel()
        {
            LoadUser();
        }

        private void LoadUser()
        {
            IsGuest = App.CurrentUser == null ||
                App.CurrentUser.Role == UserRole.Guest;
            AccountTitle = "Аккаунт";
        }
    }
}
