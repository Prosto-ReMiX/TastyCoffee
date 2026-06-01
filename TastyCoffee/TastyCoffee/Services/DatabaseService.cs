using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using TastyCoffee.Models;

namespace TastyCoffee.Services
{
    /// <summary>
    /// Сервис для работы с SQLite базой данных
    /// </summary>
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        /// <summary>
        /// Конструктор подключения к БД
        /// </summary>
        public DatabaseService()
        {
            string dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "TastyCoffee.db");

            _database = new SQLiteAsyncConnection(dbPath);

            // Создание таблицы Users
            _database.CreateTableAsync<User>().Wait();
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
    }
}
