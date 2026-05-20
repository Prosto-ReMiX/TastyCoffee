using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TastyCoffee.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Переход к авторизации
        /// </summary>
        private async void OnLoginClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Авторизация", "Открытие окна авторизации", "OK");

            // TODO:
            // await Navigation.PushAsync(new LoginPage());
        }

        /// <summary>
        /// Переход к регистрации
        /// </summary>
        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Регистрация", "Открытие окна регистрации", "OK");

            // TODO:
            // await Navigation.PushAsync(new RegisterPage());
        }

        /// <summary>
        /// Открытие справки
        /// </summary>
        private async void OnHelpClicked(object sender, EventArgs e)
        {
            await DisplayAlert(
                "Справка",
                "Мобильное приложение TastyCoffee предназначено для заказа кофе и сопутствующих товаров.",
                "OK");
        }
    }
}
