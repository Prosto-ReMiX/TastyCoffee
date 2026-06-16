using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TastyCoffee.Models;
using TastyCoffee.Services;
using TastyCoffee.Views;

namespace TastyCoffee.ViewModels
{
    public class ProductsViewModel : BaseViewModel
    {
        public ObservableCollection<ProductCardViewModel> Products { get; }
            = new ObservableCollection<ProductCardViewModel>();

        public ProductsViewModel()
        {
        }

        public async Task LoadProductsAsync()
        {
            Products.Clear();

            if (await TryLoadProductsFromApiAsync())
                return;

            await LoadProductsFromDatabaseAsync();
        }

        private async Task<bool> TryLoadProductsFromApiAsync()
        {
            try
            {
                var products = await App.Api.GetProductsAsync();
                HashSet<int> favoriteProductIds =
                    await GetApiFavoriteProductIdsAsync();

                foreach (ApiProduct product in products)
                {
                    ProductVariant variant =
                        product.Variants.FirstOrDefault();

                    if (variant == null)
                        continue;

                    ProductImageAsset image =
                        product.Images.FirstOrDefault(i =>
                            i.PackageFormatId == variant.PackageFormatId) ??
                        product.Images.FirstOrDefault(i =>
                            i.PackageFormatId == null);

                    var productCard =
                        new ProductCardViewModel(
                            product.Product,
                            variant,
                            image?.ImagePath ?? "coffee_beans.png",
                            favoriteProductIds.Contains(product.Product.Id));

                    Products.Add(productCard);
                }

                return true;
            }
            catch
            {
                Products.Clear();
                return false;
            }
        }

        private async Task LoadProductsFromDatabaseAsync()
        {
            var products = await App.Database.GetProductsAsync();
            HashSet<int> favoriteProductIds =
                await GetDatabaseFavoriteProductIdsAsync();

            foreach (var product in products)
            {
                var variants =
                    await App.Database.GetProductVariantsAsync(product.Id);

                var variant = variants.FirstOrDefault();

                if (variant == null)
                    continue;

                var image =
                    await App.Database.GetProductImageAsync(
                        product.Id,
                        variant);

                var productCard =
                    new ProductCardViewModel(
                        product,
                        variant,
                        image?.ImagePath ?? "coffee_beans.png",
                        favoriteProductIds.Contains(product.Id));

                Products.Add(productCard);
            }
        }

        private async Task<HashSet<int>> GetApiFavoriteProductIdsAsync()
        {
            if (App.CurrentUser == null)
                return new HashSet<int>();

            List<int> productIds =
                await App.Api.GetFavoriteProductIdsAsync(App.CurrentUser.Id);

            return new HashSet<int>(productIds);
        }

        private async Task<HashSet<int>> GetDatabaseFavoriteProductIdsAsync()
        {
            if (App.CurrentUser == null)
                return new HashSet<int>();

            var favorites =
                await App.Database.GetFavoritesAsync(App.CurrentUser.Id);

            return new HashSet<int>(
                favorites.Select(favorite => favorite.ProductId));
        }
    }
}
