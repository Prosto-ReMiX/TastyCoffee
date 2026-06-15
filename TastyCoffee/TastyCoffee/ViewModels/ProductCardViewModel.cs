using Newtonsoft.Json.Linq;
using System;
using System.Linq;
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
        private readonly Action<ProductCardViewModel> _removedFromFavorites;

        private bool _isFavorite;

        public int ProductId => _variant.ProductId;

        public string Name { get; }

        public string ImagePath { get; }

        public string Description { get; }

        public string PreparationText { get; }

        public string ProcessingText { get; }

        public bool IsCoffeeDetailsVisible { get; }

        public decimal Price { get; }

        public string PriceText => $"{Price:0.##} ₽";

        public bool IsFavorite
        {
            get => _isFavorite;
            set
            {
                _isFavorite = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FavoriteIconOpacity));
            }
        }

        public double FavoriteIconOpacity => IsFavorite ? 1 : 0.35;

        public ICommand AddToCartCommand { get; }

        public ICommand ToggleFavoriteCommand { get; }

        public ICommand OpenProductCommand { get; }

        public ProductCardViewModel(
            Product product,
            ProductVariant variant,
            string imagePath,
            bool? isFavorite = null,
            Action<ProductCardViewModel> removedFromFavorites = null)
        {
            _variant = variant;
            _removedFromFavorites = removedFromFavorites;

            Name = product.Name;
            ImagePath = imagePath;
            Price = variant.Price;
            IsCoffeeDetailsVisible = product.CategoryId == 1;

            JObject info = ParseCharacteristics(product.Characteristics);

            Description =
                GetFirstSentence(
                    GetStringValue(info, "description", "Description"));

            string roasting =
                GetStringValue(
                    info,
                    "Roasting",
                    "roasting",
                    "roast",
                    "Roast");

            string processing =
                GetStringValue(
                    info,
                    "Processing",
                    "processing");

            PreparationText = MapPreparationText(roasting);
            ProcessingText = processing;

            IsFavorite = isFavorite ?? false;

            AddToCartCommand =
                new Command(async () => await AddToCart());

            ToggleFavoriteCommand =
                new Command(async () => await ToggleFavorite());

            //OpenProductCommand =
            //    new Command(async () => await OpenProduct());
        }

        public async Task LoadFavoriteStatusAsync()
        {
            if (App.CurrentUser == null)
            {
                IsFavorite = false;
                return;
            }

            IsFavorite =
                await IsFavoriteAsync(
                    App.CurrentUser.Id,
                    ProductId);
        }

        private async Task AddToCart()
        {
            if (App.CurrentUser == null)
                return;

            try
            {
                await App.Api.AddToCartAsync(
                    App.CurrentUser.Id,
                    _variant.Id,
                    1);
            }
            catch
            {
                await App.Database.AddToCartAsync(
                    App.CurrentUser.Id,
                    _variant.Id,
                    1);
            }

            MessagingCenter.Send(this, "CartUpdated");
        }

        private async Task ToggleFavorite()
        {
            if (App.CurrentUser == null)
                return;

            IsFavorite = !IsFavorite;

            if (IsFavorite)
            {
                await AddFavoriteAsync(
                    App.CurrentUser.Id,
                    ProductId);
            }
            else
            {
                await RemoveFavoriteAsync(
                    App.CurrentUser.Id,
                    ProductId);

                _removedFromFavorites?.Invoke(this);
            }
        }

        private static async Task<bool> IsFavoriteAsync(
            int userId,
            int productId)
        {
            try
            {
                return await App.Api.IsFavoriteAsync(userId, productId);
            }
            catch
            {
                return await App.Database.IsFavoriteAsync(userId, productId);
            }
        }

        private static async Task AddFavoriteAsync(
            int userId,
            int productId)
        {
            try
            {
                await App.Api.AddFavoriteAsync(userId, productId);
            }
            catch
            {
                await App.Database.AddFavoriteAsync(userId, productId);
            }
        }

        private static async Task RemoveFavoriteAsync(
            int userId,
            int productId)
        {
            try
            {
                await App.Api.RemoveFavoriteAsync(userId, productId);
            }
            catch
            {
                await App.Database.RemoveFavoriteAsync(userId, productId);
            }
        }

        private static JObject ParseCharacteristics(string characteristics)
        {
            if (string.IsNullOrWhiteSpace(characteristics))
                return new JObject();

            try
            {
                return JObject.Parse(characteristics);
            }
            catch
            {
                return new JObject();
            }
        }

        private static string GetStringValue(
            JObject source,
            params string[] keys)
        {
            foreach (string key in keys)
            {
                JToken token =
                    source.Properties()
                        .FirstOrDefault(property =>
                            string.Equals(
                                property.Name,
                                key,
                                StringComparison.OrdinalIgnoreCase))
                        ?.Value;

                string value = token?.ToString();

                if (!string.IsNullOrWhiteSpace(value))
                    return value;
            }

            return string.Empty;
        }

        private static string GetFirstSentence(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            int sentenceEnd =
                text.IndexOfAny(new[] { '.', '!', '?' });

            if (sentenceEnd < 0)
                return text;

            return text.Substring(0, sentenceEnd + 1);
        }

        private static string MapPreparationText(string roasting)
        {
            if (string.IsNullOrWhiteSpace(roasting))
                return string.Empty;

            string normalized = roasting.Trim().ToLowerInvariant();

            if (normalized.Contains("свет"))
                return "Для фильтра";

            if (normalized.Contains("сред"))
                return "Для эспрессо";

            if (normalized.Contains("тем") ||
                normalized.Contains("тём"))
                return "Под молоко";

            return string.Empty;
        }

        //private async Task OpenProduct()
        //{
        //    await Application.Current.MainPage.Navigation
        //        .PushAsync(
        //            new ProductPage(ProductId));
        //}
    }
}
