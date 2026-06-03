using System;
using TastyCoffee.Models;
using TastyCoffee.Services;
using TastyCoffee.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TastyCoffee.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class RegisterPage : ContentPage
    {
        private readonly RegisterViewModel _viewModel;
        public RegisterPage()
        {
            _viewModel = new RegisterViewModel();
            BindingContext = _viewModel;
            InitializeComponent();
        }
    }
}