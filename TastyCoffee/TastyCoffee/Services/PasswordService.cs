using BCrypt.Net;

namespace TastyCoffee.Services
{
    public static class PasswordService
    {
        /// <summary>
        /// Создает хэш на основе переданного пароля.
        /// </summary>
        /// <param name="password">
        /// Пароль для которого нужно создать хэш.
        /// </param>
        /// <returns>
        /// Возвращает полученный хэш в виде string.
        /// </returns>
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Верифицирует пароль в соответствии с существующим хэшем.
        /// </summary>
        /// <param name="password">
        /// Пароль который нужно верифицировать.
        /// </param>
        /// <param name="hash">
        /// Раннее созданный хэш.
        /// </param>
        /// <returns>
        /// Возвращает true если верификация прошла успешно, в ином случае возвращает false.
        /// </returns>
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
        /// <param name="password">
        /// Пароль который нужно проверить.
        /// </param>
        /// <returns>
        /// Возвращает true в том случае когда пароль соответствует заданной сложности, в ином случае возвращает false.
        /// </returns>
        public static bool IsValidPassword(string password) => password.Length >= 8;
    }
}