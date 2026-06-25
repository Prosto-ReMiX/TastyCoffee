using TastyCoffee.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TastyCoffee.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ProfileEditPage : ContentPage
    {
        public ProfileEditPage()
        {
            InitializeComponent();
            BindingContext = new ProfileEditViewModel();
        }
    }
}
