using System.Collections.ObjectModel;

namespace TastyCoffee.ViewModels
{
    public class OrdersHistoryViewModel : BaseViewModel
    {
        public ObservableCollection<OrderHistoryItemViewModel> Orders { get; }
            = new ObservableCollection<OrderHistoryItemViewModel>();

        public bool IsEmpty => Orders.Count == 0;
    }

    public class OrderHistoryItemViewModel
    {
        public string Number { get; set; }

        public string Date { get; set; }

        public string Total { get; set; }
    }
}
