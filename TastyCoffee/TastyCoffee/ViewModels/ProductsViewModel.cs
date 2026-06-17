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
        public ObservableCollection<ProductCardViewModel> Products { get; }
            = new ObservableCollection<ProductCardViewModel>();

        public ObservableCollection<CategoryFilterViewModel> Categories { get; }
            = new ObservableCollection<CategoryFilterViewModel>();

        private int? _selectedCategoryId;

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
                await LoadCategoriesAsync();

                var products = await App.Api.GetProductsAsync(_selectedCategoryId);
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

        private async Task LoadCategoriesAsync()
        {
            if (Categories.Count > 0)
                return;

            var categories = await App.Api.GetCategoriesAsync();

            Categories.Add(
                new CategoryFilterViewModel(
                    null,
                    "Все",
                    true,
                    async category => await SelectCategoryAsync(category)));

            foreach (Category category in categories)
            {
                Categories.Add(
                    new CategoryFilterViewModel(
                        category.Id,
                        category.Name,
                        false,
                        async item => await SelectCategoryAsync(item)));
            }
        }

        private async Task SelectCategoryAsync(CategoryFilterViewModel category)
        {
            if (category.IsSelected)
                return;

            foreach (CategoryFilterViewModel item in Categories)
            {
                item.IsSelected = false;
            }

            category.IsSelected = true;
            _selectedCategoryId = category.Id;

            await LoadProductsAsync();
        }

        private async Task<HashSet<int>> GetFavoriteProductIdsAsync()
        {
            List<int> productIds =
                await App.Api.GetFavoriteProductIdsAsync(
                    App.CurrentUser?.Id ?? 0);

            return new HashSet<int>(productIds);
        }
    }

    public class CategoryFilterViewModel : BaseViewModel
    {
        private readonly System.Func<CategoryFilterViewModel, Task> _select;
        private bool _isSelected;

        public int? Id { get; }

        public string Name { get; }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(BackgroundColor));
                OnPropertyChanged(nameof(TextColor));
            }
        }

        public Color BackgroundColor =>
            IsSelected ? Color.Black : Color.White;

        public Color TextColor =>
            IsSelected ? Color.White : Color.Black;

        public ICommand SelectCommand { get; }

        public CategoryFilterViewModel(
            int? id,
            string name,
            bool isSelected,
            System.Func<CategoryFilterViewModel, Task> select)
        {
            Id = id;
            Name = name;
            _isSelected = isSelected;
            _select = select;

            SelectCommand =
                new Command(async () => await _select(this));
        }
    }
}
