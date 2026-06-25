using System.Windows.Input;
using TastyCoffee.Models;
using TastyCoffee.Views;
using Xamarin.Forms;

namespace TastyCoffee.ViewModels
{
    public class ProfileEditViewModel : BaseViewModel
    {
        private string _firstName;
        private string _lastName;
        private string _email;
        private string _phone;
        private string _address;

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

        public ICommand SaveCommand { get; }

        public ProfileEditViewModel()
        {
            User user = App.CurrentUser;

            FirstName = user?.FirstName;
            LastName = user?.LastName;
            Email = user?.Email;
            Phone = user?.Phone;
            Address = user?.Address;

            SaveCommand = new Command(async () =>
            {
                try
                {
                    User updatedUser =
                        await App.Api.UpdateProfileAsync(
                            FirstName,
                            LastName,
                            Email,
                            Phone,
                            Address);

                    App.CurrentUser = updatedUser;
                    await Application.Current.MainPage.Navigation.PopAsync();
                }
                catch
                {
                    await Application.Current.MainPage.DisplayAlert(
                        "Ошибка",
                        "Не удалось сохранить данные.",
                        "OK");
                }
            });
        }
    }
}
