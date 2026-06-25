using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using TastyCoffee.Models;
using TastyCoffee.Services;
using TastyCoffee.Views;
using Xamarin.Forms;

namespace TastyCoffee.ViewModels
{
    public class FavoritesViewModel : BaseViewModel
    {
        private bool _isEmptyStateVisible;

        public ObservableCollection<ProductCardViewModel> Products { get; }
            = new ObservableCollection<ProductCardViewModel>();

        public ICommand RefreshCommand { get; }

        public FavoritesViewModel()
        {
            RefreshCommand =
                new Command(async () => await LoadFavoritesAsync());
        }

        public bool IsEmptyStateVisible
        {
            get => _isEmptyStateVisible;
            private set
            {
                _isEmptyStateVisible = value;
                OnPropertyChanged();
            }
        }

        public async Task LoadFavoritesAsync()
        {
            IsLoading = true;
            IsEmptyStateVisible = false;
            Products.Clear();
            IsOffline = false;

            try
            {
                var products =
                    await App.Api.GetFavoriteProductsAsync(
                        App.CurrentUser?.Id ?? 0);

                foreach (ApiProduct product in products ?? Enumerable.Empty<ApiProduct>())
                {
                    ProductVariant variant =
                        product?.Variants?.FirstOrDefault();

                    if (variant == null || product.Product == null)
                        continue;

                    ProductImageAsset image =
                        product.Images?.FirstOrDefault(i =>
                            i.PackageFormatId == variant.PackageFormatId) ??
                        product.Images?.FirstOrDefault(i =>
                            i.PackageFormatId == null);

                    Products.Add(
                        new ProductCardViewModel(
                            product.Product,
                            variant,
                            image?.ImagePath ?? "coffee_beans.png",
                            true,
                            RemoveProduct));
                }
            }
            catch
            {
                Products.Clear();
                IsOffline = true;
            }
            finally
            {
                IsLoading = false;
                IsEmptyStateVisible = !IsOffline && Products.Count == 0;
            }
        }

        private void RemoveProduct(ProductCardViewModel product)
        {
            Products.Remove(product);
            IsEmptyStateVisible = Products.Count == 0;
        }
    }
}
