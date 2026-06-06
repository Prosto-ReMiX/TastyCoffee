using TastyCoffee.Services;

namespace TastyCoffeeTests.ServicesTests
{
    [TestClass]
    public sealed class ValidationServiceTests
    {
        [DataTestMethod]
        [DataRow("user@mail.ru", true)]
        [DataRow("ivan.petrov@gmail.com", true)]
        [DataRow("test123@yandex.kz", true)]
        [DataRow("usermail.ru", false)]
        [DataRow("user@", false)]
        [DataRow("@mail.ru", false)]
        [DataRow("", false)]
        [DataRow(null, false)]
        public void IsValidEmailTest(
            string email,
            bool expected)
        {
            bool result =
                ValidationService.IsValidEmail(email);

            Assert.AreEqual(expected, result);
        }
    }
}
