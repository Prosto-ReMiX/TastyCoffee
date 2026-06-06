using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Windows.Input;
using TastyCoffee.Models;
using TastyCoffee.Views;
using Xamarin.Forms;

namespace TastyCoffee.ViewModels
{
    public class ProductCardViewModel : BaseViewModel
    {
        private readonly ProductVariant _variant;

        private bool _isFavorite;

        public int ProductId => _variant.ProductId;

        public string Name { get; }

        public string ImagePath { get; }

        public string Description { get; }

        public string VariantDescription { get; }

        public decimal Price { get; }

        public bool IsFavorite
        {
            get => _isFavorite;
            set
            {
                _isFavorite = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddToCartCommand { get; }

        public ICommand ToggleFavoriteCommand { get; }

        public ICommand OpenProductCommand { get; }

        public ProductCardViewModel(
            Product product,
            ProductVariant variant,
            string imagePath)
        {
            _variant = variant;

            Name = product.Name;
            ImagePath = imagePath;
            Price = variant.Price;

            ProductInfo info = JsonConvert.DeserializeObject<ProductInfo>(product.Characteristics);

            Description = info?.Description;

            VariantDescription =
                $"{variant.Format} • {variant.PackageValue}";

            AddToCartCommand =
                new Command(async () => await AddToCart());

            ToggleFavoriteCommand =
                new Command(async () => await ToggleFavorite());

            //OpenProductCommand =
            //    new Command(async () => await OpenProduct());
        }

        private async Task AddToCart()
        {
            await App.Database.AddToCartAsync(
                App.CurrentUser.Id,
                _variant.Id,
                1);
        }

        private async Task ToggleFavorite()
        {
            IsFavorite = !IsFavorite;

            if (IsFavorite)
            {
                await App.Database.AddFavoriteAsync(
                    App.CurrentUser.Id,
                    ProductId);
            }
            else
            {
                await App.Database.RemoveFavoriteAsync(
                    App.CurrentUser.Id,
                    ProductId);
            }
        }

        //private async Task OpenProduct()
        //{
        //    await Application.Current.MainPage.Navigation
        //        .PushAsync(
        //            new ProductPage(ProductId));
        //}
    }
}