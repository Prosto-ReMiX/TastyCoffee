using System;
using System.Threading.Tasks;
using System.Windows.Input;
using TastyCoffee.Models;
using TastyCoffee.Views;
using Xamarin.Forms;

namespace TastyCoffee.ViewModels
{
    public class CartItemViewModel : BaseViewModel
    {
        private readonly CartItem _cartItem;
        private int _quantity;

        public int Id => _cartItem.Id;

        public string Name { get; }

        public string ImagePath { get; }

        public string VariantDescription { get; }

        public decimal Price { get; }

        public decimal TotalPrice => Price * Quantity;

        public int Quantity
        {
            get => _quantity;
            private set
            {
                _quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalPrice));
            }
        }

        public ICommand DecreaseQuantityCommand { get; }

        public ICommand IncreaseQuantityCommand { get; }

        public event Action<CartItemViewModel> Removed;

        public event Action QuantityChanged;

        public CartItemViewModel(
            CartItem cartItem,
            Product product,
            ProductVariant variant,
            ProductImageAsset image)
        {
            _cartItem = cartItem;

            Name = product.Name;
            ImagePath = image?.ImagePath ?? "coffee_beans.png";
            Price = variant.Price;
            Quantity = cartItem.Quantity;

            VariantDescription =
                $"{variant.PackageFormat} - {variant.PackageDescription}";

            DecreaseQuantityCommand =
                new Command(async () => await DecreaseQuantityAsync());

            IncreaseQuantityCommand =
                new Command(async () => await IncreaseQuantityAsync());
        }

        private async Task DecreaseQuantityAsync()
        {
            if (Quantity <= 1)
            {
                await RemoveFromCartAsync(Id);
                Removed?.Invoke(this);
                return;
            }

            Quantity--;
            await SaveQuantityAsync();
        }

        private async Task IncreaseQuantityAsync()
        {
            Quantity++;
            await SaveQuantityAsync();
        }

        private async Task SaveQuantityAsync()
        {
            await UpdateCartItemQuantityAsync(Id, Quantity);

            QuantityChanged?.Invoke();
        }

        private static async Task RemoveFromCartAsync(int cartItemId)
        {
            try
            {
                await App.Api.RemoveFromCartAsync(cartItemId);
            }
            catch
            {
                await App.Database.RemoveFromCartAsync(cartItemId);
            }
        }

        private static async Task UpdateCartItemQuantityAsync(
            int cartItemId,
            int quantity)
        {
            try
            {
                await App.Api.UpdateCartItemQuantityAsync(
                    cartItemId,
                    quantity);
            }
            catch
            {
                await App.Database.UpdateCartItemQuantityAsync(
                    cartItemId,
                    quantity);
            }
        }
    }
}
