using TastyCoffee.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.PlatformConfiguration.AndroidSpecific;

namespace TastyCoffee.Views
{
    public partial class MainTabsPage : Xamarin.Forms.TabbedPage
    {
        private readonly MainTabsViewModel _viewModel;

        public MainTabsPage()
        {
            InitializeComponent();
            _viewModel = new MainTabsViewModel();
            BindingContext = _viewModel;

            //BarBackgroundColor = Color.White;
            //BarTextColor = Color.Black;
            //On<Android>()
            //    .SetToolbarPlacement(ToolbarPlacement.Top);

            InitializeTabs();
        }

        private void InitializeTabs()
        {
            Children.Add(new ProductsPage
            {
                Title = "Товары",
                IconImageSource = "coffee_beans.png"
            });

            Children.Add(new FavoritesPage
            {
                Title = "Избранное",
                IconImageSource = "heart.png"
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
                    IconImageSource = "enter.png"
                });
            }
            else
            {
                Children.Add(new ProfilePage
                {
                    Title = _viewModel.AccountTitle,
                    IconImageSource = "account_icon.png"
                });
            }
        }
    }
}