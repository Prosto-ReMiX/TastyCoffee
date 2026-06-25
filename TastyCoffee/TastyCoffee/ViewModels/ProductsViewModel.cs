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
        private readonly List<ProductCardViewModel> _allProducts =
            new List<ProductCardViewModel>();
        private bool _isEmptyStateVisible;
        private string _searchText;

        public string PageTitle { get; }

        public ObservableCollection<ProductCardViewModel> Products { get; }
            = new ObservableCollection<ProductCardViewModel>();

        public ObservableCollection<CategoryFilterViewModel> Categories { get; }
            = new ObservableCollection<CategoryFilterViewModel>();

        public ICommand BackCommand { get; }

        public ICommand RefreshCommand { get; }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                ApplySearch();
            }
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

        public ProductsViewModel()
            : this(null, string.Empty)
        {
        }

        private ProductsViewModel(int? categoryId, string pageTitle)
        {
            _selectedCategoryId = categoryId;
            PageTitle = pageTitle ?? string.Empty;

            BackCommand =
                new Command(async () =>
                    await Application.Current.MainPage.Navigation.PopAsync());

            RefreshCommand =
                new Command(async () =>
                {
                    if (_selectedCategoryId.HasValue)
                        await LoadProductsAsync();
                    else
                        await LoadCatalogAsync();
                });

            EnsureCategoryButtons();
        }

        public static ProductsViewModel ForCategory(
            int? categoryId,
            string pageTitle)
        {
            return new ProductsViewModel(categoryId, pageTitle);
        }

        public async Task LoadCatalogAsync()
        {
            IsLoading = true;
            IsOffline = false;

            try
            {
                await ResolveCategoryIdsAsync();
            }
            catch
            {
                IsOffline = true;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task LoadProductsAsync()
        {
            IsLoading = true;
            IsEmptyStateVisible = false;
            Products.Clear();
            _allProducts.Clear();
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

                    _allProducts.Add(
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
            finally
            {
                IsLoading = false;
                ApplySearch();
                IsEmptyStateVisible = !IsOffline && Products.Count == 0;
            }
        }

        private void ApplySearch()
        {
            if (IsOffline)
                return;

            string query = SearchText?.Trim();
            IEnumerable<ProductCardViewModel> filtered = _allProducts;

            if (!string.IsNullOrWhiteSpace(query))
            {
                filtered = _allProducts.Where(product =>
                    Contains(product.Name, query) ||
                    Contains(product.Description, query) ||
                    Contains(product.PreparationText, query) ||
                    Contains(product.ProcessingText, query));
            }

            Products.Clear();

            foreach (ProductCardViewModel product in filtered)
                Products.Add(product);

            IsEmptyStateVisible = Products.Count == 0;
        }

        private static bool Contains(string source, string query)
        {
            return !string.IsNullOrWhiteSpace(source) &&
                source.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void EnsureCategoryButtons()
        {
            if (Categories.Count > 0)
                return;

            Categories.Add(CreateCategoryButton(
                "КОФЕ",
                "coffee_bean_icon",
                1,
                "кофе",
                "coffee"));

            Categories.Add(CreateCategoryButton(
                "ЧАЙ",
                "tea_icon",
                2,
                "чай",
                "tea"));

            Categories.Add(CreateCategoryButton(
                "АКСЕССУАРЫ",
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
                IsOffline = true;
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
