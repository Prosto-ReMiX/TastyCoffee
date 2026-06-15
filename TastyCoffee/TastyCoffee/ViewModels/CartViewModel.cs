using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TastyCoffee.Models;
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

        public string TotalPriceText => $"Итого: {TotalPrice} ₽";

        public async Task LoadCartAsync()
        {
            Items.Clear();

            if (App.CurrentUser == null)
            {
                TotalPrice = 0;
                return;
            }

            var cartItems =
                await App.Database.GetCartItemsAsync(App.CurrentUser.Id);

            foreach (CartItem cartItem in cartItems)
            {
                ProductVariant variant =
                    await App.Database.GetProductVariantAsync(
                        cartItem.ProductVariantId);

                if (variant == null)
                    continue;

                Product product =
                    await App.Database.GetProductAsync(variant.ProductId);

                if (product == null)
                    continue;

                ProductImageAsset image =
                    await App.Database.GetProductImageAsync(
                        product.Id,
                        variant);

                var itemViewModel =
                    new CartItemViewModel(
                        cartItem,
                        product,
                        variant,
                        image);

                itemViewModel.Removed += RemoveItem;
                itemViewModel.QuantityChanged += RecalculateTotal;

                Items.Add(itemViewModel);
            }

            RecalculateTotal();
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
