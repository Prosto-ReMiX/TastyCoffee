using System.Text.RegularExpressions;

namespace TastyCoffee.Services
{
    public static class ValidationService
    {
        /// <summary>
        /// Проверяет корректность формата email.
        /// </summary>
        /// <param name="email">
        /// Введенный email который нужно проверить.
        /// </param>
        /// <returns>
        /// Возвращает true если введенный email корректен заданному формату, в ином случае false.
        /// </returns>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return Regex.IsMatch(
                email,
                @"^(?=.{1,254}$)[A-Za-z0-9._%+-]+@[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)+$");
        }
    }
}