using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using TastyCoffee.Services;
using TastyCoffee.Views;
using Xamarin.Forms;

namespace TastyCoffee.ViewModels
{
    public class CartViewModel : BaseViewModel
    {
        private const int OrdersForFivePercent = 5;
        private const int OrdersForTenPercent = 10;
        private const int OrdersForFifteenPercent = 20;

        private bool _hasItems;
        private bool _isEmptyStateVisible;
        private decimal _totalPrice;
        private int _ordersCount;
        private string _recipientName;
        private string _recipientPhone;
        private string _recipientEmail;
        private string _recipientAddress;

        public ObservableCollection<CartItemViewModel> Items { get; }
            = new ObservableCollection<CartItemViewModel>();

        public ICommand RefreshCommand { get; }

        public bool HasItems
        {
            get => _hasItems;
            private set
            {
                _hasItems = value;
                OnPropertyChanged();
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

        public decimal TotalPrice
        {
            get => _totalPrice;
            private set
            {
                _totalPrice = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalPriceText));
                OnPropertyChanged(nameof(DiscountAmount));
                OnPropertyChanged(nameof(DiscountAmountText));
                OnPropertyChanged(nameof(HasDiscount));
                OnPropertyChanged(nameof(PayableTotal));
                OnPropertyChanged(nameof(PayableTotalText));
            }
        }

        public int OrdersCount
        {
            get => _ordersCount;
            private set
            {
                _ordersCount = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DiscountPercent));
                OnPropertyChanged(nameof(DiscountTitle));
                OnPropertyChanged(nameof(DiscountAmount));
                OnPropertyChanged(nameof(DiscountAmountText));
                OnPropertyChanged(nameof(HasDiscount));
                OnPropertyChanged(nameof(PayableTotal));
                OnPropertyChanged(nameof(PayableTotalText));
            }
        }

        public int DiscountPercent
        {
            get
            {
                if (OrdersCount >= OrdersForFifteenPercent)
                    return 15;

                if (OrdersCount >= OrdersForTenPercent)
                    return 10;

                if (OrdersCount >= OrdersForFivePercent)
                    return 5;

                return 0;
            }
        }

        public decimal DiscountAmount =>
            Math.Round(TotalPrice * DiscountPercent / 100m, 2);

        public bool HasDiscount => DiscountAmount > 0;

        public decimal PayableTotal => Math.Max(0, TotalPrice - DiscountAmount);

        public string TotalPriceText => $"{TotalPrice:0.##} ₽";

        public string DiscountTitle => $"Скидка пользователя {DiscountPercent}%";

        public string DiscountAmountText => $"-{DiscountAmount:0.##} ₽";

        public string PayableTotalText => $"{PayableTotal:0.##} ₽";

        public string RoastDateText => DateTime.Now.AddDays(1).ToString("d MMMM");

        public string ShipmentDateText => DateTime.Now.AddDays(2).ToString("d MMMM");

        public string DeliveryDateText =>
            $"{DateTime.Now.AddDays(5):d MMMM} - {DateTime.Now.AddDays(7):d MMMM}";

        public string RecipientName
        {
            get => _recipientName;
            set
            {
                _recipientName = value;
                OnPropertyChanged();
            }
        }

        public string RecipientPhone
        {
            get => _recipientPhone;
            set
            {
                _recipientPhone = value;
                OnPropertyChanged();
            }
        }

        public string RecipientEmail
        {
            get => _recipientEmail;
            set
            {
                _recipientEmail = value;
                OnPropertyChanged();
            }
        }

        public string RecipientAddress
        {
            get => _recipientAddress;
            set
            {
                _recipientAddress = value;
                OnPropertyChanged();
            }
        }

        public CartViewModel()
        {
            string name =
                $"{App.CurrentUser?.FirstName} {App.CurrentUser?.LastName}"
                    .Trim();

            RecipientName = name;
            RecipientPhone = App.CurrentUser?.Phone;
            RecipientEmail = App.CurrentUser?.Email;
            RecipientAddress = App.CurrentUser?.Address;
            OrdersCount = App.CurrentUser?.OrdersCount ?? 0;

            RefreshCommand =
                new Command(async () => await LoadCartAsync());
        }

        public async Task LoadCartAsync()
        {
            IsLoading = true;
            IsEmptyStateVisible = false;
            HasItems = false;
            Items.Clear();
            IsOffline = false;

            try
            {
                ApiCart cart =
                    await App.Api.GetCartAsync(App.CurrentUser?.Id ?? 0);

                foreach (ApiCartItem cartItem in cart.Items)
                {
                    var itemViewModel =
                        new CartItemViewModel(
                            cartItem.CartItem,
                            cartItem.Product,
                            cartItem.Variant,
                            cartItem.Image);

                    itemViewModel.Removed += RemoveItem;
                    itemViewModel.QuantityChanged += RecalculateTotal;

                    Items.Add(itemViewModel);
                }

                TotalPrice = cart.TotalPrice;
            }
            catch
            {
                Items.Clear();
                TotalPrice = 0;
                IsOffline = true;
            }
            finally
            {
                IsLoading = false;
                HasItems = !IsOffline && Items.Count > 0;
                IsEmptyStateVisible = !IsOffline && !HasItems;
            }
        }

        private void RemoveItem(CartItemViewModel item)
        {
            Items.Remove(item);
            HasItems = Items.Count > 0;
            IsEmptyStateVisible = !HasItems;
            RecalculateTotal();
        }

        private void RecalculateTotal()
        {
            TotalPrice = Items.Sum(item => item.TotalPrice);
        }
    }
}
