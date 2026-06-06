using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TastyCoffee.Models;
using TastyCoffee.Views;

namespace TastyCoffee.ViewModels
{
    public class ProductsViewModel : BaseViewModel
    {
        public ObservableCollection<ProductCardViewModel> Products { get; }
            = new ObservableCollection<ProductCardViewModel>();

        public ProductsViewModel()
        {
            _ = LoadProductsAsync();
        }

        public async Task LoadProductsAsync()
        {
            Products.Clear();

            var products = await App.Database.GetProductsAsync();

            foreach (var product in products)
            {
                var variants =
                    await App.Database.GetProductVariantsAsync(product.Id);

                var variant = variants.FirstOrDefault();

                if (variant == null)
                    continue;

                var image = await App.Database.GetProductImageAsync(product.Id);

                Products.Add(
                    new ProductCardViewModel(
                        product,
                        variant,
                        image.ImagePath)); // или другое свойство изображения
            }
        }
    }
}