using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TastyCoffee.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TastyCoffee.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ProfilePage : ContentPage
    {
        private readonly ProfileViewModel _viewModel;
        public ProfilePage()
        {
            _viewModel = new ProfileViewModel();
            BindingContext = _viewModel;
            InitializeComponent();
        }
    }
}