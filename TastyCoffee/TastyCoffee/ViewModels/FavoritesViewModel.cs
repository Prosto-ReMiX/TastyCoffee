using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TastyCoffee.Models;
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

            if (App.CurrentUser == null)
                return;

            var favorites =
                await App.Database.GetFavoritesAsync(App.CurrentUser.Id);

            foreach (var favorite in favorites)
            {
                Product product =
                    await App.Database.GetProductAsync(favorite.ProductId);

                if (product == null)
                    continue;

                var variants =
                    await App.Database.GetProductVariantsAsync(product.Id);

                ProductVariant variant = variants.FirstOrDefault();

                if (variant == null)
                    continue;

                ProductImageAsset image =
                    await App.Database.GetProductImageAsync(
                        product.Id,
                        variant);

                Products.Add(
                    new ProductCardViewModel(
                        product,
                        variant,
                        image?.ImagePath ?? "coffee_beans.png",
                        true,
                        RemoveProduct));
            }
        }

        private void RemoveProduct(ProductCardViewModel product)
        {
            Products.Remove(product);
        }
    }
}
