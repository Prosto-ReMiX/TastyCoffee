using System;
using System.Collections.Generic;
using System.Text;

using SQLite;

namespace TastyCoffee.Models
{
    /// <summary>
    /// Роли пользователей
    /// </summary>
    public enum UserRole
    {
        Guest,
        User,
        Manager,
        Administrator
    }

    /// <summary>
    /// Модель пользователя
    /// </summary>
    [Table("Users")]
    public class User
    {
        /// <summary>
        /// Идентификатор
        /// </summary>
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        /// Имя
        /// </summary>
        [MaxLength(50)]
        [NotNull]
        public string FirstName { get; set; }

        /// <summary>
        /// Фамилия
        /// </summary>
        [MaxLength(50)]
        [NotNull]
        public string LastName { get; set; }

        /// <summary>
        /// Роль пользователя
        /// </summary>
        [NotNull]
        public UserRole Role { get; set; }

        /// <summary>
        /// Телефон
        /// </summary>
        [MaxLength(20)]
        [Unique]
        public string Phone { get; set; }

        [NotNull]
        [MaxLength(100)]
        public string Password { get; set; }

        /// <summary>
        /// Электронная почта
        /// </summary>
        [MaxLength(100)]
        [Unique]
        public string Email { get; set; }

        /// <summary>
        /// Адрес доставки
        /// </summary>
        [MaxLength(200)]
        public string Address { get; set; }

        /// <summary>
        /// Полное имя пользователя
        /// </summary>
        [Ignore]
        public string FullName => $"{FirstName} {LastName}";
    }
}
