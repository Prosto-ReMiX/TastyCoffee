using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TastyCoffee.Models;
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

        public string TotalPriceText => $"РС‚РѕРіРѕ: {TotalPrice} в‚Ѕ";

        public async Task LoadCartAsync()
        {
            Items.Clear();

            if (App.CurrentUser == null)
            {
                TotalPrice = 0;
                return;
            }

            if (await TryLoadCartFromApiAsync())
                return;

            await LoadCartFromDatabaseAsync();
        }

        private async Task<bool> TryLoadCartFromApiAsync()
        {
            try
            {
                ApiCart cart =
                    await App.Api.GetCartAsync(App.CurrentUser.Id);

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
                return true;
            }
            catch
            {
                Items.Clear();
                return false;
            }
        }

        private async Task LoadCartFromDatabaseAsync()
        {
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
