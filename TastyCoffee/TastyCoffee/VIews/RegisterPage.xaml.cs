using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TastyCoffee.Models;
using TastyCoffee.Services;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TastyCoffee.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private async void RegisterClicked(object sender, EventArgs e)
        {
            User user = new User
            {
                FirstName = FirstNameEntry.Text,
                LastName = LastNameEntry.Text,
                Email = EmailEntry.Text,
                Phone = PhoneEntry.Text,
                Password = PasswordService.HashPassword(PasswordEntry.Text),
                Role = UserRole.User
            };

            bool result = await App.Database.RegisterUserAsync(user);

            if (!result)
            {
                await DisplayAlert(
                    "Ошибка",
                    "Пользователь уже существует",
                    "OK");

                return;
            }

            await DisplayAlert(
                "Успех",
                "Регистрация выполнена",
                "OK");

            await Navigation.PopAsync();
        }
    }
}