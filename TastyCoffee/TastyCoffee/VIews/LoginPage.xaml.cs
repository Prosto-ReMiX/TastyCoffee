using System;
using TastyCoffee.Models;
using TastyCoffee.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TastyCoffee.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LoginPage : ContentPage
    {
        private readonly LoginViewModel _viewModel;
        public LoginPage()
        {
            _viewModel = new LoginViewModel();
            BindingContext = _viewModel;
            InitializeComponent();
        }
    }
}