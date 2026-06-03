
using TastyCoffee.Services;

namespace TastyCoffeeTests.ServicesTests
{
    [TestClass]
    public class PasswordServiceTests
    {
        [DataTestMethod]
        [DataRow("Password123", "Password123", true)]
        [DataRow("Qwerty123", "Qwerty123", true)]
        [DataRow("Password123", "WrongPassword", false)]
        [DataRow("Admin123", "admin123", false)]
        public void VerifyPasswordTest(
           string originalPassword,
           string enteredPassword,
           bool expected)
        {
            // Arrange
            string hash =
                PasswordService.HashPassword(
                    originalPassword);

            // Act
            bool result =
                PasswordService.VerifyPassword(
                    enteredPassword,
                    hash);

            // Assert
            Assert.AreEqual(expected, result);
        }
    }
}
