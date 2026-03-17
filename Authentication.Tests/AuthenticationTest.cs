//using Authentication.Application.DTOs.Login;
//using Authentication.Application.IServices;
//using Authentication.Application.Services;
//using Authentication.Domain.Entities;
//using BuildingBlocks.Exceptions;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Moq;
//using System;
//using System.Threading.Tasks;

//namespace Authentication.Tests
//{
//    [TestClass]
//    public sealed class AuthenticationTest
//    {
//        private Mock<IUserRepository> _mockUserRepo;
//        private Mock<IPasswordHasher> _mockHasher;
//        private Mock<IJwtService> _mockJwt;
//        private Mock<IMailService> _mockMail;
//        private Mock<IOtpRepository> _mockOtp;
//        private Mock<IUnitOfWork> _mockUow;
//        private AuthenticationService _service;

//        [TestInitialize]
//        public void Setup()
//        {
//            _mockUserRepo = new Mock<IUserRepository>();
//            _mockHasher = new Mock<IPasswordHasher>();
//            _mockJwt = new Mock<IJwtService>();
//            _mockMail = new Mock<IMailService>();
//            _mockOtp = new Mock<IOtpRepository>();
//            _mockUow = new Mock<IUnitOfWork>();

//            _service = new AuthenticationService(
//                _mockUserRepo.Object,
//                _mockHasher.Object,
//                _mockJwt.Object,
//                _mockMail.Object,
//                _mockOtp.Object,
//                _mockUow.Object
//            );
//        }

//        [TestMethod]
//        public async Task LoginAsync_ShouldThrow_WhenUserNotFound()
//        {
//            _mockUserRepo.Setup(r => r.GetUserByUsernameAsync("abc")).ReturnsAsync((User?)null);
//            _mockUserRepo.Setup(r => r.GetUserByEmailAsync("abc")).ReturnsAsync((User?)null);

//            await Assert.ThrowsExceptionAsync<NotFoundException>(() =>
//                _service.LoginAsync(new LoginRequest { EmailOrUsername = "abc", Password = "123" }));
//        }

//        [TestMethod]
//        public async Task LoginAsync_ShouldThrow_WhenEmailNotActive()
//        {
//            var user = new User { Username = "u", Email = "e", isActiveMail = false, Status = "Pending" };
//            _mockUserRepo.Setup(r => r.GetUserByUsernameAsync("u")).ReturnsAsync(user);

//            await Assert.ThrowsExceptionAsync<UnauthorizedException>(() =>
//                _service.LoginAsync(new LoginRequest { EmailOrUsername = "u", Password = "123" }));
//        }

//        [TestMethod]
//        public async Task LoginAsync_ShouldThrow_WhenPasswordWrong()
//        {
//            var user = new User { Username = "u", Email = "e", isActiveMail = true, Status = "Active", PasswordHash = "hash" };
//            _mockUserRepo.Setup(r => r.GetUserByUsernameAsync("u")).ReturnsAsync(user);
//            _mockHasher.Setup(h => h.VerifyPassword("123", "hash")).Returns(false);

//            await Assert.ThrowsExceptionAsync<UnauthorizedException>(() =>
//                _service.LoginAsync(new LoginRequest { EmailOrUsername = "u", Password = "123" }));
//        }

//        [TestMethod]
//        public async Task LoginAsync_ShouldReturnToken_WhenValid()
//        {
//            var user = new User { Username = "u", Email = "e", isActiveMail = true, Status = "Active", PasswordHash = "hash", Role = new Role { Name = "Admin" } };
//            _mockUserRepo.Setup(r => r.GetUserByUsernameAsync("u")).ReturnsAsync(user);
//            _mockHasher.Setup(h => h.VerifyPassword("123", "hash")).Returns(true);
//            _mockJwt.Setup(j => j.GenerateToken(user)).Returns("jwt-token");

//            var result = await _service.LoginAsync(new LoginRequest { EmailOrUsername = "u", Password = "123" });

//            Assert.AreEqual("jwt-token", result.Token);
//            Assert.AreEqual("u", result.Username);
//            Assert.AreEqual("Admin", result.Role);
//        }
//    }
//}
