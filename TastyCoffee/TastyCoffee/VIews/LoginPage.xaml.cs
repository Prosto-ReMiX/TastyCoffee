using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TastyCoffee.Models;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TastyCoffee.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void LoginClicked(object sender, EventArgs e)
        {
            User user = await App.Database.LoginAsync(
                EmailEntry.Text,
                PasswordEntry.Text);

            if (user == null)
            {
                await DisplayAlert(
                    "Ошибка",
                    "Неверный логин или пароль",
                    "OK");

                return;
            }

            await DisplayAlert(
                "Успех",
                $"Здравствуйте, {user.FirstName}",
                "OK");

            // Далее переход на каталог
        }
    }
}