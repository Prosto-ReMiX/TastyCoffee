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
                if (await RemoveFromCartAsync(Id))
                    Removed?.Invoke(this);

                return;
            }

            if (await SaveQuantityAsync(Quantity - 1))
                Quantity--;
        }

        private async Task IncreaseQuantityAsync()
        {
            if (await SaveQuantityAsync(Quantity + 1))
                Quantity++;
        }

        private async Task<bool> SaveQuantityAsync(int quantity)
        {
            if (!await UpdateCartItemQuantityAsync(Id, quantity))
                return false;

            QuantityChanged?.Invoke();
            return true;
        }

        private static async Task<bool> RemoveFromCartAsync(int cartItemId)
        {
            try
            {
                await App.Api.RemoveFromCartAsync(cartItemId);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static async Task<bool> UpdateCartItemQuantityAsync(
            int cartItemId,
            int quantity)
        {
            try
            {
                await App.Api.UpdateCartItemQuantityAsync(
                    cartItemId,
                    quantity);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
