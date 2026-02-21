using FestivalFusion.API.Controllers;
using FestivalFusion.API.Models.Domain;
using FestivalFusion.API.Models.DTO;
using FestivalFusion.API.Repositories.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Xunit;

namespace FestivalFusion.Tests.Controllers
{
    public class AuthControllerTests
    {
        private static Mock<UserManager<ApplicationUser>> CreateUserManagerMock()
        {
            // Minimal mock setup for UserManager
            var store = new Mock<IUserStore<ApplicationUser>>();
            return new Mock<UserManager<ApplicationUser>>(
                store.Object, null, null, null, null, null, null, null, null);
        }

        private static object? GetAnonymousProperty(object value, string propertyName)
        {
            if (value == null) return null;
            // Try common dictionary-like access first
            if (value is IDictionary<string, object> dict && dict.ContainsKey(propertyName))
                return dict[propertyName];

            // Try reflection (anonymous object)
            var prop = value.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (prop != null)
                return prop.GetValue(value);

            return null;
        }

        private static bool IsValidationProblemResult(ObjectResult obj)
        {
            if (obj == null) return false;

            // If the result value is ValidationProblemDetails, it should contain Errors
            if (obj.Value is ValidationProblemDetails vpd)
            {
                return vpd.Errors != null && vpd.Errors.Count > 0;
            }

            if (obj.Value is ProblemDetails pd)
            {
                if (pd.Status.HasValue && pd.Status.Value == 400) return true;
                if (!string.IsNullOrEmpty(pd.Title) || !string.IsNullOrEmpty(pd.Detail)) return true;
            }

            return false;
        }

        [Fact]
        public async Task Register_Succeeds_ReturnsOk()
        {
            var userManagerMock = CreateUserManagerMock();
            var tokenRepoMock = new Mock<ITokenRepository>();

            // CreateAsync succeeds
            userManagerMock
                .Setup(um => um.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);

            // AddToRoleAsync succeeds for any role
            userManagerMock
                .Setup(um => um.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);

            var controller = new AuthController(userManagerMock.Object, tokenRepoMock.Object);

            var request = new RegisterRequestDto
            {
                Email = "test@example.com",
                Password = "Password!23",
                FirstName = "John",
                LastName = "Doe",
                Address = "123 Main St",
                PhoneNumber = "1234567890",
                Roles = new[] { "Reader", "Writer" }
            };

            var result = await controller.Register(request);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(ok.Value);

            // Reflection used to read anonymous object's Email property (works for anonymous objects)
            var emailVal = GetAnonymousProperty(ok.Value!, "Email") as string;
            Assert.Equal("test@example.com", emailVal);

            // Check FirstName
            var firstNameVal = GetAnonymousProperty(ok.Value!, "FirstName") as string;
            Assert.Equal("John", firstNameVal);

            // Roles might be returned as array; attempt to read via reflection
            var rolesObj = GetAnonymousProperty(ok.Value!, "Roles");
            Assert.NotNull(rolesObj);
        }

        [Fact]
        public async Task Register_InvalidRole_ReturnsValidationProblem()
        {
            var userManagerMock = CreateUserManagerMock();
            var tokenRepoMock = new Mock<ITokenRepository>();

            userManagerMock
                .Setup(um => um.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);

            var controller = new AuthController(userManagerMock.Object, tokenRepoMock.Object);

            var request = new RegisterRequestDto
            {
                Email = "test2@example.com",
                Password = "Password!23",
                FirstName = "Jane",
                LastName = "Smith",
                Address = "456 Oak Ave",
                PhoneNumber = "0987654321",
                Roles = new[] { "InvalidRole" } // not in validRoles list
            };

            var result = await controller.Register(request);

            var obj = Assert.IsType<ObjectResult>(result);

            // Assert that the ObjectResult contains Problem/Validation details
            Assert.True(IsValidationProblemResult(obj), "Expected a validation/problem response indicating invalid role(s).");
        }

        [Fact]
        public async Task Register_CreateFails_ReturnsValidationProblem()
        {
            var userManagerMock = CreateUserManagerMock();
            var tokenRepoMock = new Mock<ITokenRepository>();

            // CreateAsync fails with an error
            var failed = IdentityResult.Failed(new IdentityError { Description = "Bad password" });
            userManagerMock
                .Setup(um => um.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .ReturnsAsync(failed);

            var controller = new AuthController(userManagerMock.Object, tokenRepoMock.Object);

            var request = new RegisterRequestDto
            {
                Email = "bad@example.com",
                Password = "weak",
                FirstName = "Bad",
                LastName = "User",
                Address = "No Address",
                PhoneNumber = "0000000000",
                Roles = null
            };

            var result = await controller.Register(request);

            var obj = Assert.IsType<ObjectResult>(result);
            Assert.True(IsValidationProblemResult(obj), "Expected a validation/problem response when user creation fails.");
        }

        [Fact]
        public async Task Login_Succeeds_ReturnsOkWithTokenAndRoles()
        {
            var userManagerMock = CreateUserManagerMock();
            var tokenRepoMock = new Mock<ITokenRepository>();

            var identityUser = new ApplicationUser
            {
                Email = "login@example.com",
                UserName = "login@example.com",
                FirstName = "Login",
                LastName = "User",
                Address = "Login Address",
                PhoneNumber = "1112223333"
            };

            userManagerMock
                .Setup(um => um.FindByEmailAsync(It.Is<string>(s => s == "login@example.com")))
                .ReturnsAsync(identityUser);

            userManagerMock
                .Setup(um => um.CheckPasswordAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .ReturnsAsync(true);

            userManagerMock
                .Setup(um => um.GetRolesAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(new List<string> { "Reader", "Writer" });

            tokenRepoMock
                .Setup(tr => tr.CreateJwtToken(It.IsAny<ApplicationUser>(), It.IsAny<List<string>>()))
                .Returns("mocked-jwt-token");

            var controller = new AuthController(userManagerMock.Object, tokenRepoMock.Object);

            var request = new LoginRequestDto
            {
                Email = "login@example.com",
                Password = "Password!23"
            };

            var result = await controller.Login(request);

            var ok = Assert.IsType<OkObjectResult>(result);
            var dto = Assert.IsType<LoginResponseDto>(ok.Value);
            Assert.Equal("mocked-jwt-token", dto.Token);
            Assert.Equal("Login", dto.FirstName);
            Assert.Equal("User", dto.LastName);
            Assert.Contains("Reader", dto.Roles);
        }

        [Fact]
        public async Task Login_WrongCredentials_ReturnsValidationProblem()
        {
            var userManagerMock = CreateUserManagerMock();
            var tokenRepoMock = new Mock<ITokenRepository>();

            // User not found
            userManagerMock
                .Setup(um => um.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            var controller = new AuthController(userManagerMock.Object, tokenRepoMock.Object);

            var request = new LoginRequestDto
            {
                Email = "noone@example.com",
                Password = "bad"
            };

            var result = await controller.Login(request);

            var obj = Assert.IsType<ObjectResult>(result);
            Assert.True(IsValidationProblemResult(obj), "Expected a validation/problem response for wrong credentials.");
        }
    }
}
