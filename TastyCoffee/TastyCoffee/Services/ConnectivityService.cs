using System.Threading.Tasks;
using Xamarin.Essentials;

namespace TastyCoffee.Services
{
    public class ConnectivityService
    {
        public bool HasInternet =>
            Connectivity.NetworkAccess == NetworkAccess.Internet;

        public async Task<bool> IsOnlineAsync()
        {
            if (!HasInternet)
                return false;

            return await Views.App.Api.IsAvailableAsync();
        }
    }
}
