using NUnit.Framework;
using UserManagementSystem.Services;
using UserManagementSystem.Security;
using System;

namespace UserManagementSystem.Tests
{
    [TestFixture]
    public class UserServiceTests
    {
        private UserService _userService;

        [SetUp]
        public void Setup()
        {
            _userService = new UserService();
        }

        // ---------------------------
        // AUTHENTICATION TESTS
        // ---------------------------

        [Test]
        public void Register_Should_Create_User_Successfully()
        {
            // Arrange
            string username = "testuser";
            string password = "Password@123";
            string email = "testuser@gmail.com";

            // Act
            _userService.Register(username, password, email);

            // Assert
            bool isAuthenticated = _userService.Authenticate(username, password);
            Assert.IsTrue(isAuthenticated);
        }

        [Test]
        public void Authenticate_Should_Return_False_For_Wrong_Password()
        {
            // Arrange
            string username = "user1";
            string password = "Correct@123";
            string wrongPassword = "Wrong@123";
            string email = "user1@gmail.com";

            _userService.Register(username, password, email);

            // Act
            bool result = _userService.Authenticate(username, wrongPassword);

            // Assert
            Assert.IsFalse(result);
        }

        // ---------------------------
        // PASSWORD HASHING TEST
        // ---------------------------

        [Test]
        public void Password_Should_Be_Hashed()
        {
            // Arrange
            string password = "MySecretPassword";

            // Act
            string hashedPassword = PasswordHasher.HashPassword(password);

            // Assert
            Assert.AreNotEqual(password, hashedPassword);
        }

        // ---------------------------
        // ENCRYPTION / DECRYPTION TEST
        // ---------------------------

        [Test]
        public void Encrypt_And_Decrypt_Should_Return_Original_Data()
        {
            // Arrange
            string originalData = "Sensitive User Data";

            // Act
            string encrypted = EncryptionHelper.Encrypt(originalData);
            string decrypted = EncryptionHelper.Decrypt(encrypted);

            // Assert
            Assert.AreEqual(originalData, decrypted);
        }

        // ---------------------------
        // ERROR HANDLING TEST
        // ---------------------------

        [Test]
        public void Register_Should_Throw_Exception_For_Duplicate_User()
        {
            // Arrange
            string username = "duplicateUser";
            string password = "Password@123";
            string email = "dup@gmail.com";

            _userService.Register(username, password, email);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                _userService.Register(username, password, email));
        }
    }
}
