using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using TastyCoffee.Models;
using Xamarin.Essentials;

namespace TastyCoffee.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly List<Uri> _baseAddresses;
        private const string GuestSessionHeader = "X-Guest-Session";
        private const string GuestSessionStorageKey = "guest_session_key";
        private string _jwtToken;
        private string _guestSessionKey;

        public ApiService(params string[] baseUrls)
        {
            _baseAddresses = baseUrls
                .Select(baseUrl => new Uri(baseUrl))
                .ToList();

            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(5)
            };
        }

        public async Task<bool> IsAvailableAsync()
        {
            foreach (Uri baseAddress in _baseAddresses)
            {
                try
                {
                    using (HttpResponseMessage response =
                        await _httpClient.GetAsync(CreateUri(baseAddress, "api/health")))
                    {
                        if (response.IsSuccessStatusCode)
                            return true;
                    }
                }
                catch
                {
                }
            }

            return false;
        }

        public async Task<string> CheckApiAsync()
        {
            var builder = new StringBuilder();
            string[] endpoints =
            {
                "api/Health",
                "api/Categories",
                "api/Products?categoryId=1"
            };

            foreach (Uri baseAddress in _baseAddresses)
            {
                builder.AppendLine(baseAddress.ToString());

                foreach (string endpoint in endpoints)
                {
                    builder.AppendLine(
                        await CheckApiEndpointAsync(baseAddress, endpoint));
                }

                builder.AppendLine();
            }

            return builder.ToString().TrimEnd();
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            List<CategoryDto> categories =
                await GetAsync<List<CategoryDto>>("api/categories");

            return categories
                .Select(category => new Category
                {
                    Id = category.Id,
                    Name = category.Name
                })
                .ToList();
        }

        public async Task<User> LoginAsync(string email, string password)
        {
            await EnsureGuestSessionAsync();

            AuthResponseDto response =
                await SendAsync<AuthResponseDto>(
                    HttpMethod.Post,
                    "api/auth/login",
                    new LoginRequest
                    {
                        Email = email,
                        Password = password
                    });

            ApplyToken(response.Token);

            return MapUser(response.User);
        }

        public async Task<User> RegisterAsync(
            string firstName,
            string lastName,
            string email,
            string phone,
            string password,
            string address = "")
        {
            await EnsureGuestSessionAsync();

            AuthResponseDto response =
                await SendAsync<AuthResponseDto>(
                    HttpMethod.Post,
                    "api/auth/register",
                    new RegisterRequest
                    {
                        FirstName = firstName,
                        LastName = lastName,
                        Email = email,
                        Phone = phone,
                        Password = password,
                        Address = address
                    });

            ApplyToken(response.Token);

            return MapUser(response.User);
        }

        public async Task<List<ApiProduct>> GetProductsAsync(int? categoryId = null)
        {
            string url = categoryId.HasValue
                ? $"api/products?categoryId={categoryId.Value}"
                : "api/products";

            List<ProductDto> products =
                await GetAsync<List<ProductDto>>(url);

            return products.Select(MapProduct).ToList();
        }

        public async Task<ApiProduct> GetProductAsync(int productId)
        {
            ProductDto product =
                await GetAsync<ProductDto>($"api/products/{productId}");

            return MapProduct(product);
        }

        public async Task<List<ApiProduct>> GetFavoriteProductsAsync(int userId = 0)
        {
            await EnsureGuestSessionAsync();

            List<FavoriteDto> favorites =
                await GetAsync<List<FavoriteDto>>("api/favorites");

            return favorites
                .Where(favorite => favorite.Product != null)
                .Select(favorite => MapProduct(favorite.Product))
                .ToList();
        }

        public async Task<List<int>> GetFavoriteProductIdsAsync(int userId = 0)
        {
            await EnsureGuestSessionAsync();

            List<FavoriteDto> favorites =
                await GetAsync<List<FavoriteDto>>("api/favorites");

            return favorites
                .Select(favorite => favorite.ProductId)
                .Distinct()
                .ToList();
        }

        public async Task<bool> IsFavoriteAsync(int userId, int productId)
        {
            await EnsureGuestSessionAsync();

            FavoriteStatusDto status =
                await GetAsync<FavoriteStatusDto>(
                    $"api/favorites/{productId}/status");

            return status.IsFavorite;
        }

        public async Task AddFavoriteAsync(int userId, int productId)
        {
            await EnsureGuestSessionAsync();

            await SendAsync(
                HttpMethod.Post,
                $"api/favorites/{productId}",
                null);
        }

        public async Task RemoveFavoriteAsync(int userId, int productId)
        {
            await EnsureGuestSessionAsync();

            await SendAsync(
                HttpMethod.Delete,
                $"api/favorites/{productId}",
                null);
        }

        public async Task<ApiCart> GetCartAsync(int userId = 0)
        {
            await EnsureGuestSessionAsync();

            CartDto cart =
                await GetAsync<CartDto>("api/cart");

            return new ApiCart
            {
                OwnerType = cart.OwnerType,
                OwnerId = cart.OwnerId,
                TotalPrice = cart.TotalPrice,
                Items = cart.Items.Select(MapCartItem).ToList()
            };
        }

        public async Task AddToCartAsync(int userId, int variantId, int quantity)
        {
            await EnsureGuestSessionAsync();

            await SendAsync(
                HttpMethod.Post,
                "api/cart/items",
                new AddCartItemRequest
                {
                    VariantId = variantId,
                    Quantity = quantity
                });
        }

        public async Task UpdateCartItemQuantityAsync(int cartItemId, int quantity)
        {
            await SendAsync(
                HttpMethod.Put,
                $"api/cart/items/{cartItemId}",
                new UpdateCartItemQuantityRequest
                {
                    Quantity = quantity
                });
        }

        public async Task RemoveFromCartAsync(int cartItemId)
        {
            await SendAsync(
                HttpMethod.Delete,
                $"api/cart/items/{cartItemId}",
                null);
        }

        private async Task<T> GetAsync<T>(string url)
        {
            Exception lastException = null;

            foreach (Uri baseAddress in _baseAddresses)
            {
                try
                {
                    using (var request = new HttpRequestMessage(
                        HttpMethod.Get,
                        CreateUri(baseAddress, url)))
                    {
                        ApplyAuthorizationHeader(request);

                        using (HttpResponseMessage response =
                            await _httpClient.SendAsync(request))
                        {
                            response.EnsureSuccessStatusCode();

                            string content = await response.Content.ReadAsStringAsync();
                            return JsonConvert.DeserializeObject<T>(content);
                        }
                    }
                }
                catch (Exception ex)
                {
                    lastException = ex;
                }
            }

            throw lastException ?? new InvalidOperationException("API request failed.");
        }

        private async Task<string> CheckApiEndpointAsync(
            Uri baseAddress,
            string relativeUrl)
        {
            Uri requestUri = CreateUri(baseAddress, relativeUrl);
            DateTime startedAt = DateTime.UtcNow;

            try
            {
                using (var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    requestUri))
                using (HttpResponseMessage response =
                    await _httpClient.SendAsync(request))
                {
                    string content =
                        await response.Content.ReadAsStringAsync();

                    return FormatApiCheckResult(
                        relativeUrl,
                        $"{(int)response.StatusCode} {response.ReasonPhrase}",
                        content.Length,
                        startedAt);
                }
            }
            catch (Exception ex)
            {
                return FormatApiCheckResult(
                    relativeUrl,
                    $"{ex.GetType().Name}: {ex.Message}",
                    null,
                    startedAt);
            }
        }

        private static string FormatApiCheckResult(
            string relativeUrl,
            string status,
            int? contentLength,
            DateTime startedAt)
        {
            int elapsedMs =
                (int)(DateTime.UtcNow - startedAt).TotalMilliseconds;

            string sizeText = contentLength.HasValue
                ? $", {contentLength.Value} chars"
                : string.Empty;

            return $"{relativeUrl}: {status}, {elapsedMs} ms{sizeText}";
        }

        private async Task SendAsync(
            HttpMethod method,
            string url,
            object body)
        {
            await SendAsync<object>(method, url, body);
        }

        private async Task<T> SendAsync<T>(
            HttpMethod method,
            string url,
            object body)
        {
            Exception lastException = null;

            foreach (Uri baseAddress in _baseAddresses)
            {
                try
                {
                    using (var request = new HttpRequestMessage(
                        method,
                        CreateUri(baseAddress, url)))
                    {
                        ApplyAuthorizationHeader(request);

                        if (body != null)
                        {
                            string json = JsonConvert.SerializeObject(body);
                            request.Content =
                                new StringContent(json, Encoding.UTF8, "application/json");
                        }

                        using (HttpResponseMessage response =
                            await _httpClient.SendAsync(request))
                        {
                            response.EnsureSuccessStatusCode();

                            if (typeof(T) == typeof(object))
                                return default(T);

                            string content =
                                await response.Content.ReadAsStringAsync();

                            return JsonConvert.DeserializeObject<T>(content);
                        }
                    }
                }
                catch (Exception ex)
                {
                    lastException = ex;
                }
            }

            throw lastException ?? new InvalidOperationException("API request failed.");
        }

        private void ApplyToken(string token)
        {
            _jwtToken = token;
            _guestSessionKey = null;
            SecureStorage.Remove(GuestSessionStorageKey);
        }

        private async Task EnsureGuestSessionAsync()
        {
            if (!string.IsNullOrWhiteSpace(_jwtToken) ||
                !string.IsNullOrWhiteSpace(_guestSessionKey))
                return;

            _guestSessionKey =
                await SecureStorage.GetAsync(GuestSessionStorageKey);

            if (!string.IsNullOrWhiteSpace(_guestSessionKey))
                return;

            GuestSessionDto session =
                await SendAsync<GuestSessionDto>(
                    HttpMethod.Post,
                    "api/guest/session",
                    null);

            _guestSessionKey = session.SessionKey;

            await SecureStorage.SetAsync(
                GuestSessionStorageKey,
                _guestSessionKey);
        }

        private void ApplyAuthorizationHeader(HttpRequestMessage request)
        {
            if (!string.IsNullOrWhiteSpace(_jwtToken))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", _jwtToken);
                return;
            }

            if (!string.IsNullOrWhiteSpace(_guestSessionKey))
            {
                request.Headers.Remove(GuestSessionHeader);
                request.Headers.Add(GuestSessionHeader, _guestSessionKey);
            }
        }

        private static Uri CreateUri(Uri baseAddress, string relativeUrl)
        {
            return new Uri(baseAddress, relativeUrl);
        }

        private static User MapUser(UserDto dto)
        {
            Enum.TryParse(dto.Role, out UserRole role);

            return new User
            {
                Id = dto.Id,
                FirstName = dto.FirstName ?? string.Empty,
                LastName = dto.LastName ?? string.Empty,
                Role = role,
                Phone = dto.Phone ?? string.Empty,
                Email = dto.Email ?? string.Empty,
                Address = dto.Address ?? string.Empty
            };
        }

        private static ApiProduct MapProduct(ProductDto dto)
        {
            var product = new Product
            {
                Id = dto.Id,
                Name = dto.Name ?? string.Empty,
                Characteristics = dto.Characteristics ?? string.Empty,
                CategoryId = dto.CategoryId
            };

            List<ProductVariant> variants =
                (dto.Variants ?? new List<VariantDto>()).Select(variant => new ProductVariant
                {
                    Id = variant.Id,
                    ProductId = dto.Id,
                    PackageFormatId = variant.PackageFormatId,
                    Price = variant.Price,
                    PackageValue = variant.PackageValue,
                    QuantityInStock = variant.QuantityInStock,
                    PackageFormat = variant.PackageFormat ?? string.Empty,
                    PackageUnit = variant.PackageUnit ?? string.Empty
                }).ToList();

            List<ProductImageAsset> images =
                (dto.Images ?? new List<ImageDto>()).Select(image => new ProductImageAsset
                {
                    Id = image.Id,
                    ProductId = dto.Id,
                    PackageFormatId = image.PackageFormatId,
                    ImagePath = NormalizeImagePath(image.ImagePath),
                    ImageType = (ImageType)image.ImageType
                }).ToList();

            return new ApiProduct
            {
                Product = product,
                Variants = variants,
                Images = images
            };
        }

        private static ApiCartItem MapCartItem(CartItemDto dto)
        {
            var product = new Product
            {
                Id = dto.ProductId ?? 0,
                Name = dto.ProductName ?? string.Empty,
                Characteristics = dto.ProductCharacteristics ?? string.Empty
            };

            var variant = new ProductVariant
            {
                Id = dto.VariantId,
                ProductId = dto.ProductId ?? 0,
                Price = dto.UnitPrice,
                PackageValue = dto.PackageValue,
                PackageFormat = dto.PackageFormat ?? string.Empty,
                PackageUnit = dto.PackageUnit ?? string.Empty
            };

            var cartItem = new CartItem
            {
                Id = dto.Id,
                OwnerType = dto.OwnerType,
                OwnerId = dto.OwnerId,
                ProductVariantId = dto.VariantId,
                Quantity = dto.Quantity
            };

            var image = new ProductImageAsset
            {
                ProductId = dto.ProductId ?? 0,
                ImagePath = NormalizeImagePath(dto.ImagePath)
            };

            return new ApiCartItem
            {
                CartItem = cartItem,
                Product = product,
                Variant = variant,
                Image = image
            };
        }

        private static string NormalizeImagePath(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return "coffee_beans.png";

            string normalized = imagePath
                .Trim()
                .Replace("\\", "/");

            int separatorIndex = normalized.LastIndexOf('/');

            if (separatorIndex >= 0 && separatorIndex < normalized.Length - 1)
                normalized = normalized.Substring(separatorIndex + 1);

            if (normalized.StartsWith("@drawable/", StringComparison.OrdinalIgnoreCase))
                normalized = normalized.Substring("@drawable/".Length);

            if (normalized.StartsWith("drawable/", StringComparison.OrdinalIgnoreCase))
                normalized = normalized.Substring("drawable/".Length);

            return string.IsNullOrWhiteSpace(normalized)
                ? "coffee_beans.png"
                : normalized;
        }

        private class CategoryDto
        {
            public int Id { get; set; }

            public string Name { get; set; }
        }

        private class LoginRequest
        {
            public string Email { get; set; }

            public string Password { get; set; }
        }

        private class RegisterRequest
        {
            public string FirstName { get; set; }

            public string LastName { get; set; }

            public string Email { get; set; }

            public string Phone { get; set; }

            public string Password { get; set; }

            public string Address { get; set; }
        }

        private class AuthResponseDto
        {
            public UserDto User { get; set; }

            public string Token { get; set; }

            public DateTime ExpiresAt { get; set; }
        }

        private class GuestSessionDto
        {
            public string SessionKey { get; set; }

            public DateTime? ExpiresAt { get; set; }
        }

        private class UserDto
        {
            public int Id { get; set; }

            public string FirstName { get; set; }

            public string LastName { get; set; }

            public string Role { get; set; }

            public string Phone { get; set; }

            public string Email { get; set; }

            public string Address { get; set; }
        }

        private class ProductDto
        {
            public int Id { get; set; }

            public string Name { get; set; }

            public string Characteristics { get; set; }

            public int CategoryId { get; set; }

            public List<ImageDto> Images { get; set; } =
                new List<ImageDto>();

            public List<VariantDto> Variants { get; set; } =
                new List<VariantDto>();
        }

        private class ImageDto
        {
            public int Id { get; set; }

            public string ImagePath { get; set; }

            public int ImageType { get; set; }

            public int? PackageFormatId { get; set; }
        }

        private class VariantDto
        {
            public int Id { get; set; }

            public decimal Price { get; set; }

            public int PackageFormatId { get; set; }

            public int PackageValue { get; set; }

            public int QuantityInStock { get; set; }

            public string PackageFormat { get; set; }

            public string PackageUnit { get; set; }
        }

        private class FavoriteDto
        {
            public string OwnerType { get; set; }

            public int OwnerId { get; set; }

            public int ProductId { get; set; }

            public ProductDto Product { get; set; }
        }

        private class FavoriteStatusDto
        {
            public bool IsFavorite { get; set; }
        }

        private class CartDto
        {
            public string OwnerType { get; set; }

            public int OwnerId { get; set; }

            public List<CartItemDto> Items { get; set; } =
                new List<CartItemDto>();

            public decimal TotalPrice { get; set; }
        }

        private class CartItemDto
        {
            public int Id { get; set; }

            public string OwnerType { get; set; }

            public int OwnerId { get; set; }

            public int VariantId { get; set; }

            public int Quantity { get; set; }

            public decimal UnitPrice { get; set; }

            public int? ProductId { get; set; }

            public string ProductName { get; set; }

            public string ProductCharacteristics { get; set; }

            public string PackageFormat { get; set; }

            public string PackageUnit { get; set; }

            public int PackageValue { get; set; }

            public string ImagePath { get; set; }
        }

        private class AddCartItemRequest
        {
            public int VariantId { get; set; }

            public int Quantity { get; set; }
        }

        private class UpdateCartItemQuantityRequest
        {
            public int Quantity { get; set; }
        }
    }

    public class ApiProduct
    {
        public Product Product { get; set; }

        public List<ProductVariant> Variants { get; set; } =
            new List<ProductVariant>();

        public List<ProductImageAsset> Images { get; set; } =
            new List<ProductImageAsset>();
    }

    public class ApiCart
    {
        public string OwnerType { get; set; }

        public int OwnerId { get; set; }

        public decimal TotalPrice { get; set; }

        public List<ApiCartItem> Items { get; set; } =
            new List<ApiCartItem>();
    }

    public class ApiCartItem
    {
        public CartItem CartItem { get; set; }

        public Product Product { get; set; }

        public ProductVariant Variant { get; set; }

        public ProductImageAsset Image { get; set; }
    }
}
