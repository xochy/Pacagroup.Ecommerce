using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Pacagroup.Ecommerce.Application.Interface.UseCases;

namespace Pacagroup.Ecommerce.Application.Test
{
    [TestClass]
    public sealed class UsersApplicationTest
    {
        private static WebApplicationFactory<Program> _factory = null;
        private static IServiceScopeFactory _scopeFactory = null;

        [ClassInitialize]
        public static void ClassInitialize(TestContext context)
        {
            _factory = new CustomWebApplicationFactory();
            _scopeFactory = _factory.Services.GetRequiredService<IServiceScopeFactory>();
        }

        [TestMethod]
        public void Authenticate_NoUsernameSend_ReturnsValidationErrorMessage()
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<IUsersApplication>();

            // Arrange
            var userName = string.Empty;
            var password = "password";
            var expected = "'User Name' must not be empty.";

            // Act
            var result = context.Authenticate(userName, password).Result;

            // Assert
            Assert.AreEqual(expected, result.Errors.FirstOrDefault()?.ErrorMessage);
        }

        [TestMethod]
        public void Authenticate_NoPasswordSend_ReturnsValidationErrorMessage()
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<IUsersApplication>();

            // Arrange
            var userName = "testuser";
            var password = string.Empty;
            var expected = "'Password' must not be empty.";

            // Act
            var result = context.Authenticate(userName, password).Result;

            // Assert
            Assert.AreEqual(expected, result.Errors.FirstOrDefault()?.ErrorMessage);
        }

        [TestMethod]
        public void Authenticate_ValidCredentials_ReturnsSuccessResponse()
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<IUsersApplication>();

            // Arrange
            var userName = "Xochy";
            var password = "password";
            var expected = "User authenticated successfully.";

            // Act
            var result = context.Authenticate(userName, password).Result;

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.IsNotNull(result.Data);
            Assert.AreEqual(expected, result.Message);
        }

        [TestMethod]
        public void Authenticate_InvalidCredentials_ReturnsErrorResponse()
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<IUsersApplication>();

            // Arrange
            var userName = "invaliduser";
            var password = "wrongpassword";
            var expected = "Invalid username or password.";

            // Act
            var result = context.Authenticate(userName, password).Result;

            // Assert
            Assert.IsNull(result.Data);
            Assert.AreEqual(expected, result.Message);
        }
    }
}
