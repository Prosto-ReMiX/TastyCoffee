using SQLite;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using TastyCoffee.Models;
using static SQLite.SQLite3;

namespace TastyCoffee.Services
{
    /// <summary>
    /// Сервис для работы с SQLite базой данных.
    /// </summary>
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        /// <summary>
        /// Конструктор подключения к БД
        /// </summary>
        public DatabaseService(string databasePath)
        {
            _database = new SQLiteAsyncConnection(databasePath);

            // Создание таблицы Users
            //_database.CreateTableAsync<User>().Wait();
        }

        #region Users

        /// <summary>
        /// Получить всех пользователей
        /// </summary>
        public async Task<List<User>> GetUsersAsync()
        {
            return await _database.Table<User>().ToListAsync();
        }

        /// <summary>
        /// Получить пользователя по Id
        /// </summary>
        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _database.Table<User>()
                                  .FirstOrDefaultAsync(u => u.Id == id);
        }

        /// <summary>
        /// Добавить пользователя
        /// </summary>
        public async Task<int> AddUserAsync(User user)
        {
            return await _database.InsertAsync(user);
        }

        /// <summary>
        /// Обновить пользователя
        /// </summary>
        public async Task<int> UpdateUserAsync(User user)
        {
            return await _database.UpdateAsync(user);
        }
 
        /// <summary>
        /// Удалить пользователя
        /// </summary>
        public async Task<int> DeleteUserAsync(User user)
        {
            return await _database.DeleteAsync(user);
        }

        /// <summary>
        /// Авторизация пользователя
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public async Task<User> LoginAsync(string email, string password)
        {
            User user = await _database.Table<User>()
                .FirstOrDefaultAsync(
                    u => u.Email == email);

            if (user == null)
                return null;

            bool valid = PasswordService.VerifyPassword(password, user.Password);

            return valid ? user : null;
        }

        /// <summary>
        /// Проверка существования пользователя
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public async Task<bool> UserExistsAsync(string email)
        {
            var user = await _database.Table<User>()
                .FirstOrDefaultAsync(u => u.Email == email);

            return user != null;
        }

        /// <summary>
        /// Регистрация пользователя
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<bool> RegisterUserAsync(User user)
        {
            if (await UserExistsAsync(user.Email))
                return false;

            await _database.InsertAsync(user);

            return true;
        }

        #endregion

        #region Products

        public async Task<List<Product>> GetProductsAsync()
        {
            return await _database.Table<Product>()
                .ToListAsync();
        }

        public async Task<Product> GetProductAsync(int productId)
        {
            return await _database.Table<Product>()
                .FirstOrDefaultAsync(
                    p => p.Id == productId);
        }
        #endregion

        #region ProductVariants

        public async Task<List<ProductVariant>> GetProductVariantsAsync(int productId)
        {
            List<ProductVariant> variants =
                await _database.Table<ProductVariant>()
                .Where(v => v.ProductId == productId)
                .ToListAsync();

            await EnrichVariantsAsync(variants);

            return variants;
        }

        public async Task<ProductVariant> GetProductVariantAsync(int variantId)
        {
            ProductVariant variant =
                await _database.Table<ProductVariant>()
                .FirstOrDefaultAsync(
                    v => v.Id == variantId);

            if (variant != null)
            {
                await EnrichVariantAsync(variant);
            }

            return variant;
        }

        public async Task<List<ProductVariant>> GetAllVariantsAsync()
        {
            List<ProductVariant> variants =
                await _database.Table<ProductVariant>()
                .ToListAsync();

            await EnrichVariantsAsync(variants);

            return variants;
        }

        public async Task AddProductVariantAsync(ProductVariant variant)
        {
            await _database.InsertAsync(variant);
        }
        #endregion

        #region Images

        public async Task<ProductImageAsset> GetProductImageAsync(
            int productId,
            ProductVariant variant = null)
        {
            if (variant != null)
            {
                ProductImageAsset variantImage =
                    await _database.Table<ProductImageAsset>()
                        .FirstOrDefaultAsync(i =>
                            i.ProductId == productId &&
                            i.PackageFormatId == variant.PackageFormatId);

                if (variantImage != null)
                {
                    return variantImage;
                }
            }

            ProductImageAsset productImage =
                await _database.Table<ProductImageAsset>()
                .FirstOrDefaultAsync(i =>
                    i.ProductId == productId &&
                    i.PackageFormatId == null);

            return productImage;
        }
        #endregion

        #region PackageFormats

        private async Task EnrichVariantsAsync(
            List<ProductVariant> variants)
        {
            foreach (ProductVariant variant in variants)
            {
                await EnrichVariantAsync(variant);
            }
        }

        private async Task EnrichVariantAsync(
            ProductVariant variant)
        {
            PackageFormatOption format =
                await _database.Table<PackageFormatOption>()
                    .FirstOrDefaultAsync(f =>
                        f.Id == variant.PackageFormatId);

            if (format == null)
                return;

            PackageUnitOption unit =
                await _database.Table<PackageUnitOption>()
                    .FirstOrDefaultAsync(u =>
                        u.Id == format.PackageUnitId);

            variant.PackageFormat = format.DisplayName;
            variant.PackageUnit = unit?.DisplayName ?? string.Empty;
        }
        #endregion

        #region Favorites

        public async Task AddFavoriteAsync(int userId, int productId)
        {
            Favorite favorite =
                await _database.Table<Favorite>()
                    .FirstOrDefaultAsync(f =>
                        f.UserId == userId &&
                        f.ProductId == productId);

            if (favorite == null)
            {
                await _database.InsertAsync(new Favorite
                {
                    UserId = userId,
                    ProductId = productId
                });
            }
        }

        public async Task RemoveFavoriteAsync(int userId, int productId)
        {
            Favorite favorite =
                await _database.Table<Favorite>()
                    .FirstOrDefaultAsync(f =>
                        f.UserId == userId &&
                        f.ProductId == productId);

            if (favorite != null)
            {
                await _database.DeleteAsync(favorite);
            }
        }

        public async Task<bool> IsFavoriteAsync(int userId, int productId)
        {
            Favorite favorite =
                await _database.Table<Favorite>()
                    .FirstOrDefaultAsync(f =>
                        f.UserId == userId &&
                        f.ProductId == productId);

            return favorite != null;
        }

        public async Task<List<Favorite>> GetFavoritesAsync(int userId)
        {
            return await _database.Table<Favorite>()
                .Where(f => f.UserId == userId)
                .ToListAsync();
        }
        #endregion

        #region CartItems

        public async Task AddToCartAsync(int userId, int productVariantId, int quantity)
        {
            CartItem item =
                await _database.Table<CartItem>()
                    .FirstOrDefaultAsync(c =>
                        c.UserId == userId &&
                        c.ProductVariantId == productVariantId);

            if (item == null)
            {
                await _database.InsertAsync(new CartItem
                {
                    UserId = userId,
                    ProductVariantId = productVariantId,
                    Quantity = quantity
                });
            }
            else
            {
                item.Quantity += quantity;

                await _database.UpdateAsync(item);
            }
        }

        public async Task RemoveFromCartAsync(int cartItemId)
        {
            await _database.DeleteAsync<CartItem>(cartItemId);
        }

        public async Task UpdateCartItemQuantityAsync(int cartItemId, int quantity)
        {
            CartItem item = await _database.Table<CartItem>()
                    .FirstOrDefaultAsync(c =>
                    c.Id == cartItemId);

            if (item == null)
                return;

            item.Quantity = quantity;

            await _database.UpdateAsync(item);
        }

        public async Task ClearCartAsync(int userId)
        {
            List<CartItem> items =
                await _database.Table<CartItem>()
                    .Where(c => c.UserId == userId)
                    .ToListAsync();

            foreach (CartItem item in items)
            {
                await _database.DeleteAsync(item);
            }
        }

        public async Task<List<CartItem>> GetCartItemsAsync(int userId)
        {
            return await _database.Table<CartItem>()
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }
        #endregion
    }
}
