using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TastyCoffee.Models;
using TastyCoffee.Services;
using TastyCoffee.Views;

namespace TastyCoffee.ViewModels
{
    public class FavoritesViewModel : BaseViewModel
    {
        public ObservableCollection<ProductCardViewModel> Products { get; }
            = new ObservableCollection<ProductCardViewModel>();

        public async Task LoadFavoritesAsync()
        {
            Products.Clear();

            if (!await RefreshOnlineStatusAsync())
                return;

            try
            {
                var products =
                    await App.Api.GetFavoriteProductsAsync(
                        App.CurrentUser?.Id ?? 0);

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
                            true,
                            RemoveProduct));
                }
            }
            catch
            {
                Products.Clear();
                IsOffline = true;
            }
        }

        private void RemoveProduct(ProductCardViewModel product)
        {
            Products.Remove(product);
        }
    }
}
