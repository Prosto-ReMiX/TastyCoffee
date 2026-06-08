using TastyCoffee.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TastyCoffee.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CartPage : ContentPage
    {
        private readonly CartViewModel _viewModel;

        public CartPage()
        {
            InitializeComponent();

            _viewModel = new CartViewModel();
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            MessagingCenter.Subscribe<ProductCardViewModel>(
                this,
                "CartUpdated",
                async _ => await _viewModel.LoadCartAsync());

            await _viewModel.LoadCartAsync();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            MessagingCenter.Unsubscribe<ProductCardViewModel>(
                this,
                "CartUpdated");
        }
    }
}
