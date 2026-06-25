using System;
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
    public class GuestViewModel : BaseViewModel
    {
        private const decimal DiscountRate = 0.12m;

        public ObservableCollection<DiscountCoffeeViewModel> DiscountCoffees { get; }
            = new ObservableCollection<DiscountCoffeeViewModel>();

        public bool IsAuthBlockVisible =>
            App.CurrentUser == null ||
            App.CurrentUser.Role == UserRole.Guest;

        public ICommand LoginCommand { get; }

        public ICommand RegisterCommand { get; }

        public ICommand RefreshCommand { get; }

        public GuestViewModel()
        {
            LoginCommand = new Command(async () =>
            {
                await Application.Current.MainPage.Navigation
                    .PushAsync(new LoginPage());
            });

            RegisterCommand = new Command(async () =>
            {
                await Application.Current.MainPage.Navigation
                    .PushAsync(new RegisterPage());
            });

            RefreshCommand =
                new Command(async () => await LoadDiscountCoffeesAsync());
        }

        public async Task LoadDiscountCoffeesAsync()
        {
            IsLoading = true;
            IsOffline = false;

            try
            {
                DiscountCoffees.Clear();

                var products = await App.Api.GetProductsAsync(1);

                foreach (ApiProduct product in products.Take(2))
                {
                    ProductVariant variant =
                        product.Variants?.FirstOrDefault();

                    if (variant == null || product.Product == null)
                        continue;

                    ProductImageAsset image =
                        product.Images?.FirstOrDefault(i =>
                            i.PackageFormatId == variant.PackageFormatId) ??
                        product.Images?.FirstOrDefault(i =>
                            i.PackageFormatId == null);

                    decimal oldPrice = variant.Price;
                    decimal discountPrice =
                        Math.Round(oldPrice * (1 - DiscountRate), 0);

                    DiscountCoffees.Add(
                        new DiscountCoffeeViewModel(
                            product.Product.Name,
                            GetProcessing(product.Product.Characteristics),
                            image?.ImagePath ?? "coffee_beans.png",
                            $"{discountPrice:0.##} ₽",
                            $"{oldPrice:0.##} ₽"));
                }
            }
            catch
            {
                DiscountCoffees.Clear();
                IsOffline = true;
            }
            finally
            {
                IsLoading = false;
            }
        }

        private static string GetProcessing(string characteristics)
        {
            if (string.IsNullOrWhiteSpace(characteristics))
                return string.Empty;

            const string key = "\"Processing\"";
            int keyIndex =
                characteristics.IndexOf(
                    key,
                    StringComparison.OrdinalIgnoreCase);

            if (keyIndex < 0)
                return string.Empty;

            int colonIndex = characteristics.IndexOf(':', keyIndex);
            if (colonIndex < 0)
                return string.Empty;

            int valueStart = characteristics.IndexOf('"', colonIndex + 1);
            if (valueStart < 0)
                return string.Empty;

            int valueEnd = characteristics.IndexOf('"', valueStart + 1);
            if (valueEnd < 0)
                return string.Empty;

            return characteristics.Substring(
                valueStart + 1,
                valueEnd - valueStart - 1);
        }
    }

    public class DiscountCoffeeViewModel
    {
        public string Name { get; }

        public string Processing { get; }

        public string ImagePath { get; }

        public string DiscountPrice { get; }

        public string OldPrice { get; }

        public DiscountCoffeeViewModel(
            string name,
            string processing,
            string imagePath,
            string discountPrice,
            string oldPrice)
        {
            Name = name;
            Processing = processing;
            ImagePath = imagePath;
            DiscountPrice = discountPrice;
            OldPrice = oldPrice;
        }
    }
}
