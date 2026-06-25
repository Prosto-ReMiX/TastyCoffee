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
            NavigationPage.SetHasNavigationBar(this, false);
            _viewModel = new MainTabsViewModel();
            BindingContext = _viewModel;

            BarBackgroundColor = Color.White;
            BarTextColor = Color.Black;
            SelectedTabColor = Color.Black;
            UnselectedTabColor = Color.FromHex("#777777");
            On<Android>()
                .SetToolbarPlacement(ToolbarPlacement.Bottom);
                

            InitializeTabs();
        }

        private void InitializeTabs()
        {
            Children.Add(new GuestPage
            {
                Title = string.Empty,
                IconImageSource = "home_tab.png"
            });

            Children.Add(new ProductsPage
            {
                Title = string.Empty,
                IconImageSource = "catalog_tab.png"
            });

            Children.Add(new FavoritesPage
            {
                Title = string.Empty,
                IconImageSource = "heart"
            });

            Children.Add(new CartPage
            {
                Title = string.Empty,
                IconImageSource = "cart_v2.png"
            });

            if (_viewModel.IsGuest)
            {
                Children.Add(new LoginPage
                {
                    Title = string.Empty,
                    IconImageSource = "enter.png"
                });
            }
            else
            {
                Children.Add(new ProfilePage
                {
                    Title = string.Empty,
                    IconImageSource = "account_icon.png"
                });
            }
        }
    }
}
