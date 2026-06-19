using TastyCoffee.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TastyCoffee.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CategoryProductsPage : ContentPage
    {
        private readonly ProductsViewModel _viewModel;

        public CategoryProductsPage(int? categoryId, string pageTitle)
        {
            InitializeComponent();

            Title = pageTitle;
            _viewModel = ProductsViewModel.ForCategory(categoryId, pageTitle);
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await _viewModel.LoadProductsAsync();
        }
    }
}
