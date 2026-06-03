using TastyCoffee.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TastyCoffee.Views
{
    public partial class MainTabsPage : TabbedPage
    {
        private readonly MainTabsViewModel _viewModel;

        public MainTabsPage()
        {
            _viewModel = new MainTabsViewModel();

            BindingContext = _viewModel;

            InitializeTabs();
        }

        private void InitializeTabs()
        {
            Children.Add(new ProductsPage
            {
                Title = "Товары",
                IconImageSource = "products.png"
            });

            Children.Add(new FavoritesPage
            {
                Title = "Избранное",
                IconImageSource = "favorites.png"
            });

            Children.Add(new CartPage
            {
                Title = "Корзина",
                IconImageSource = "cart.png"
            });

            if (_viewModel.IsGuest)
            {
                Children.Add(new GuestPage
                {
                    Title = _viewModel.AccountTitle,
                    IconImageSource = "account.png"
                });
            }
            else
            {
                Children.Add(new ProfilePage
                {
                    Title = _viewModel.AccountTitle,
                    IconImageSource = "account.png"
                });
            }
        }
    }
}