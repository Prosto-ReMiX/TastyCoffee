using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TastyCoffee.ViewModels
{
    public class BaseViewModel : INotifyPropertyChanged
    {
        private bool _isOffline;

        public event PropertyChangedEventHandler PropertyChanged;

        public bool IsOffline
        {
            get => _isOffline;
            protected set
            {
                _isOffline = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsOnline));
            }
        }

        public bool IsOnline => !IsOffline;

        protected void OnPropertyChanged(
            [CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
