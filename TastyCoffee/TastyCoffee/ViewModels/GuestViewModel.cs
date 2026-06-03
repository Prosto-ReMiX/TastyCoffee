using System.Windows.Input;
using Xamarin.Forms;
using TastyCoffee.Views;

namespace TastyCoffee.ViewModels
{
    public class GuestViewModel : BaseViewModel
    {
        public ICommand LoginCommand { get; }

        public ICommand RegisterCommand { get; }

        public GuestViewModel()
        {
            LoginCommand = new Command(async () =>
            {
                await Application.Current.MainPage.Navigation
                    .PushAsync(new LoginPage());
            });

            RegisterCommand = new Command(async () =>
            {
                await Application.Current.MainPage.Navigation
                    .PushAsync(new RegisterPage());
            });
        }
    }
}