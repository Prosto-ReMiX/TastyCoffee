using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TastyCoffee.Services;
using TastyCoffee.Views;

namespace TastyCoffee.ViewModels
{
    public class CartViewModel : BaseViewModel
    {
        private decimal _totalPrice;

        public ObservableCollection<CartItemViewModel> Items { get; }
            = new ObservableCollection<CartItemViewModel>();

        public decimal TotalPrice
        {
            get => _totalPrice;
            private set
            {
                _totalPrice = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalPriceText));
            }
        }

        public string TotalPriceText => $"Итого: {TotalPrice:0.##} ₽";

        public async Task LoadCartAsync()
        {
            Items.Clear();

            if (!await RefreshOnlineStatusAsync())
            {
                TotalPrice = 0;
                return;
            }

            try
            {
                ApiCart cart =
                    await App.Api.GetCartAsync(App.CurrentUser?.Id ?? 0);

                foreach (ApiCartItem cartItem in cart.Items)
                {
                    var itemViewModel =
                        new CartItemViewModel(
                            cartItem.CartItem,
                            cartItem.Product,
                            cartItem.Variant,
                            cartItem.Image);

                    itemViewModel.Removed += RemoveItem;
                    itemViewModel.QuantityChanged += RecalculateTotal;

                    Items.Add(itemViewModel);
                }

                TotalPrice = cart.TotalPrice;
            }
            catch
            {
                Items.Clear();
                TotalPrice = 0;
                IsOffline = true;
            }
        }

        private void RemoveItem(CartItemViewModel item)
        {
            Items.Remove(item);
            RecalculateTotal();
        }

        private void RecalculateTotal()
        {
            TotalPrice = Items.Sum(item => item.TotalPrice);
        }
    }
}
