using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TastyCoffee.Services;
using TastyCoffee.Views;

namespace TastyCoffee.ViewModels
{
    public class CartViewModel : BaseViewModel
    {
        private bool _isEmptyStateVisible;
        private decimal _totalPrice;

        public ObservableCollection<CartItemViewModel> Items { get; }
            = new ObservableCollection<CartItemViewModel>();

        public bool IsEmptyStateVisible
        {
            get => _isEmptyStateVisible;
            private set
            {
                _isEmptyStateVisible = value;
                OnPropertyChanged();
            }
        }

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
            IsLoading = true;
            IsEmptyStateVisible = false;
            Items.Clear();
            IsOffline = false;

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
            }
            finally
            {
                IsLoading = false;
                IsEmptyStateVisible = Items.Count == 0;
            }
        }

        private void RemoveItem(CartItemViewModel item)
        {
            Items.Remove(item);
            IsEmptyStateVisible = Items.Count == 0;
            RecalculateTotal();
        }

        private void RecalculateTotal()
        {
            TotalPrice = Items.Sum(item => item.TotalPrice);
        }
    }
}
