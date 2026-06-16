using System.Collections.Generic;
using System.Collections.ObjectModel;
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

            if (!await RefreshOnlineStatusAsync())
                return;

            try
            {
                var products = await App.Api.GetProductsAsync();
                HashSet<int> favoriteProductIds =
                    await GetFavoriteProductIdsAsync();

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

                    Products.Add(
                        new ProductCardViewModel(
                            product.Product,
                            variant,
                            image?.ImagePath ?? "coffee_beans.png",
                            favoriteProductIds.Contains(product.Product.Id)));
                }
            }
            catch
            {
                Products.Clear();
                IsOffline = true;
            }
        }

        private async Task<HashSet<int>> GetFavoriteProductIdsAsync()
        {
            List<int> productIds =
                await App.Api.GetFavoriteProductIdsAsync(
                    App.CurrentUser?.Id ?? 0);

            return new HashSet<int>(productIds);
        }
    }
}
