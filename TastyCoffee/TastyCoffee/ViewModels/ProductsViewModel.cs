using System;
using System.Collections.Generic;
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
    public class ProductsViewModel : BaseViewModel
    {
        private readonly int? _selectedCategoryId;
        private bool _isEmptyStateVisible;

        public string PageTitle { get; }

        public ObservableCollection<ProductCardViewModel> Products { get; }
            = new ObservableCollection<ProductCardViewModel>();

        public ObservableCollection<CategoryFilterViewModel> Categories { get; }
            = new ObservableCollection<CategoryFilterViewModel>();

        public bool IsEmptyStateVisible
        {
            get => _isEmptyStateVisible;
            private set
            {
                _isEmptyStateVisible = value;
                OnPropertyChanged();
            }
        }

        public ProductsViewModel()
        {
            PageTitle = "Каталог";
            EnsureCategoryButtons();
        }

        private ProductsViewModel(int? categoryId, string pageTitle)
        {
            _selectedCategoryId = categoryId;
            PageTitle = pageTitle;
        }

        public static ProductsViewModel ForCategory(
            int? categoryId,
            string pageTitle)
        {
            return new ProductsViewModel(categoryId, pageTitle);
        }

        public async Task LoadCatalogAsync()
        {
            await ResolveCategoryIdsAsync();
        }

        public async Task LoadProductsAsync()
        {
            IsLoading = true;
            IsEmptyStateVisible = false;
            Products.Clear();
            IsOffline = false;

            try
            {
                List<ApiProduct> products =
                    await App.Api.GetProductsAsync(_selectedCategoryId);

                HashSet<int> favoriteProductIds =
                    await GetFavoriteProductIdsAsync();

                foreach (ApiProduct product in products ?? new List<ApiProduct>())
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
                            favoriteProductIds.Contains(product.Product.Id)));
                }
            }
            catch
            {
                Products.Clear();
            }
            finally
            {
                IsLoading = false;
                IsEmptyStateVisible = Products.Count == 0;
            }
        }

        private void EnsureCategoryButtons()
        {
            if (Categories.Count > 0)
                return;

            Categories.Add(
                CreateCategoryButton(
                    "Кофе",
                    "coffee_bean_icon",
                    1,
                    "кофе",
                    "coffee"));

            Categories.Add(
                CreateCategoryButton(
                    "Чай",
                    "tea_icon",
                    2,
                    "чай",
                    "tea"));

            Categories.Add(
                CreateCategoryButton(
                    "Аксессуары",
                    "accessories_scale_icon",
                    3,
                    "аксесс",
                    "accessor"));
        }

        private CategoryFilterViewModel CreateCategoryButton(
            string displayName,
            string icon,
            int fallbackId,
            params string[] aliases)
        {
            return new CategoryFilterViewModel(
                fallbackId,
                displayName,
                icon,
                aliases,
                async item => await OpenCategoryPageAsync(item));
        }

        private async Task ResolveCategoryIdsAsync()
        {
            try
            {
                List<Category> categories =
                    await App.Api.GetCategoriesAsync();

                foreach (CategoryFilterViewModel button in Categories)
                {
                    Category category =
                        categories.FirstOrDefault(item =>
                            button.Aliases.Any(alias =>
                                (item.Name ?? string.Empty)
                                    .IndexOf(
                                        alias,
                                        StringComparison.OrdinalIgnoreCase) >= 0));

                    if (category != null)
                    {
                        button.Id = category.Id;
                    }
                }
            }
            catch
            {
            }
        }

        private async Task OpenCategoryPageAsync(CategoryFilterViewModel category)
        {
            await Application.Current.MainPage.Navigation.PushAsync(
                new CategoryProductsPage(category.Id, category.Name));
        }

        private async Task<HashSet<int>> GetFavoriteProductIdsAsync()
        {
            try
            {
                List<int> productIds =
                    await App.Api.GetFavoriteProductIdsAsync(
                        App.CurrentUser?.Id ?? 0);

                return new HashSet<int>(productIds);
            }
            catch
            {
                return new HashSet<int>();
            }
        }
    }

    public class CategoryFilterViewModel
    {
        private readonly Func<CategoryFilterViewModel, Task> _select;

        public int? Id { get; set; }

        public string Name { get; }

        public string Icon { get; }

        public IReadOnlyList<string> Aliases { get; }

        public ICommand SelectCommand { get; }

        public CategoryFilterViewModel(
            int? id,
            string name,
            string icon,
            IReadOnlyList<string> aliases,
            Func<CategoryFilterViewModel, Task> select)
        {
            Id = id;
            Name = name;
            Icon = icon;
            Aliases = aliases;
            _select = select;

            SelectCommand =
                new Command(async () => await _select(this));
        }
    }
}
