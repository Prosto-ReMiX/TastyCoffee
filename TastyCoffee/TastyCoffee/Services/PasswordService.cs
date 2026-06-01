using BCrypt.Net;

namespace TastyCoffee.Services
{
    public static class PasswordService
    {
        /// <summary>
        /// Создать хэш пароля
        /// </summary>
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Проверить пароль
        /// </summary>
        public static bool VerifyPassword(
            string password,
            string hash)
        {
            return BCrypt.Net.BCrypt.Verify(
                password,
                hash);
        }

        /// <summary>
        /// Проверка сложности пароля
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        public static bool IsValidPassword(string password)
        {
            return password.Length >= 8;
        }
    }
}