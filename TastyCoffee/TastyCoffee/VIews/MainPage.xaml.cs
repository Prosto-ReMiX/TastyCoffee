using System;
using TastyCoffee.ViewModels;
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
            BindingContext = new MainViewModel();
        }

        /// <summary>
        /// Переход к авторизации
        /// </summary>
        private async void OnLoginClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new LoginPage());
        }

        /// <summary>
        /// Переход к регистрации
        /// </summary>
        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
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
