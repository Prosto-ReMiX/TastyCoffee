using TastyCoffee.ViewModels;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TastyCoffee.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class OrdersHistoryPage : ContentPage
    {
        public OrdersHistoryPage()
        {
            InitializeComponent();
            BindingContext = new OrdersHistoryViewModel();
        }
    }
}
