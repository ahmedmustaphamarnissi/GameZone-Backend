using Business_Layer;
using GameZoneBack.Controllers;
using GameZoneBack.Models;
using Microsoft.AspNetCore.Mvc;
using Models.DTO.Auth;
using Moq;

namespace GameZone.Tests.Auth;

public class loginTest
{

    [Fact]
    public async Task Login_WhenOneOftheFieldsIsEmpty_ReturnsBadRequest()
    {
        //Arrange
        var personServiceMock = new Mock<IPersonService>();
        var userServiceMock = new Mock<IUserService>();
        var countryServiceMock = new Mock<ICountryService>();

        var controller = new AuthController(
            personServiceMock.Object,
            userServiceMock.Object,
            countryServiceMock.Object);

        var request = new LoginRequest { EmailOrUsername = "user", Password = "" }; // Simulate a null request

        //Act
        var result = await controller.Login(request);

        //Assert

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Missing required fields.", badRequest.Value);
    }
    [Fact]
    public async Task Login_WhenOneOftheFieldsIsNull_ReturnsBadRequest()
    {
        //Arrange
        var personServiceMock = new Mock<IPersonService>();
        var userServiceMock = new Mock<IUserService>();
        var countryServiceMock = new Mock<ICountryService>();

        var controller = new AuthController(
            personServiceMock.Object,
            userServiceMock.Object,
            countryServiceMock.Object);

        var request = new LoginRequest { EmailOrUsername = "user", Password = null }; // Simulate a null request

        //Act
        var result = await controller.Login(request);

        //Assert

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Missing required fields.", badRequest.Value);
    }

    [Fact]
    public async Task Login_WhenTheRequestIsNull_ReturnsBadRequest()
    {
        //Arrange
        var personServiceMock = new Mock<IPersonService>();
        var userServiceMock = new Mock<IUserService>();
        var countryServiceMock = new Mock<ICountryService>();

        var controller = new AuthController(
            personServiceMock.Object,
            userServiceMock.Object,
            countryServiceMock.Object);

        LoginRequest? request = null; // Simulate a null request

        //Act
        var result = await controller.Login(request);

        //Assert

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Missing required fields.", badRequest.Value);
    }

    [Fact]
    public async Task Login_WhenPasswordWrong_ReturnsUnauthorized()
    {
        // Arrange
        var personServiceMock = new Mock<IPersonService>();
        var userServiceMock = new Mock<IUserService>();
        var countryServiceMock = new Mock<ICountryService>();

        var controller = new AuthController(
            personServiceMock.Object,
            userServiceMock.Object,
            countryServiceMock.Object);

        var request = new LoginRequest
        {
            EmailOrUsername = "test@test.com",
            Password = "wrongPassword"
        };

        // Create a real BCrypt hash for another password
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword("correctPassword");

        var person = new Person
        {
            Email = "test@test.com",
            User = new User
            {
                Password = hashedPassword
            }
        };

        personServiceMock
            .Setup(x => x.GetPersonByEmailAsync(request.EmailOrUsername))
            .ReturnsAsync(person);

        // Act
        var result = await controller.Login(request);

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal("Invalid Credentials", unauthorized.Value);
    }

    [Fact]
    public async Task Login_WhenPersonAndUserAreNull_ReturnsNotFound()
    {
        // Arrange
        var personServiceMock = new Mock<IPersonService>();
        var userServiceMock = new Mock<IUserService>();
        var countryServiceMock = new Mock<ICountryService>();

        var controller = new AuthController(
            personServiceMock.Object,
            userServiceMock.Object,
            countryServiceMock.Object);

        var request = new LoginRequest
        {
            EmailOrUsername = "test@test.com",
            Password = "wrongPassword"
        };



        personServiceMock
            .Setup(x => x.GetPersonByEmailAsync(request.EmailOrUsername))
            .ReturnsAsync((Person?)null);

        userServiceMock
            .Setup(x => x.GetUserByUserNameAsync(request.EmailOrUsername))
            .ReturnsAsync((User?)null);
        // Act
        var result = await controller.Login(request);

        // Assert
        var NotFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("User not found.", NotFound.Value);
    }

    [Fact]
    public async Task Login_WhenPersonIsNullAndUserIsNull_ReturnsUnauthorized()
    {
        // Arrange
        var personServiceMock = new Mock<IPersonService>();
        var userServiceMock = new Mock<IUserService>();
        var countryServiceMock = new Mock<ICountryService>();

        var controller = new AuthController(
            personServiceMock.Object,
            userServiceMock.Object,
            countryServiceMock.Object);

        var request = new LoginRequest
        {
            EmailOrUsername = "test@test.com",
            Password = "wrongPassword"
        };

        // Create a real BCrypt hash for another password
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword("correctPassword");

        var user = new User
        {
            UserName = request.EmailOrUsername,
            Password = hashedPassword
        };

        personServiceMock
            .Setup(x => x.GetPersonByEmailAsync(request.EmailOrUsername))
            .ReturnsAsync((Person?)null);

        userServiceMock
            .Setup(x => x.GetUserByUserNameAsync(request.EmailOrUsername))
            .ReturnsAsync(user);

        // Act
        var result = await controller.Login(request);

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal("Invalid Credentials", unauthorized.Value);
    }

    [Fact]
    public async Task Login_WhenTheUserIsNotActive_ReturnsUnauthorized()
    {
        // Arrange
        var personServiceMock = new Mock<IPersonService>();
        var userServiceMock = new Mock<IUserService>();
        var countryServiceMock = new Mock<ICountryService>();

        var controller = new AuthController(
            personServiceMock.Object,
            userServiceMock.Object,
            countryServiceMock.Object);

        var request = new LoginRequest
        {
            EmailOrUsername = "test@test.com",
            Password = "correctPassword"
        };

        // Create a real BCrypt hash for another password
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword("correctPassword");

        var person = new Person
        {
            Grade = new Grade { GradeName = "Customer" },
            Email = "test@test.com",
            User = new User
            {
                Password = hashedPassword,
                Status = new PeopleStatus
                {
                    StatusName = "Inactive",
                    Description = "Your account is inactive"
                }
            }
        };

        personServiceMock
            .Setup(x => x.GetPersonByEmailAsync(request.EmailOrUsername))
            .ReturnsAsync(person);

        // Act
        var result = await controller.Login(request);

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal(person.User.Status.Description, unauthorized.Value);
    }

    [Fact]
    public async Task Login_WhenTheEmployeeIsNotActive_ReturnsUnauthorized()
    {
        // Arrange
        var personServiceMock = new Mock<IPersonService>();
        var userServiceMock = new Mock<IUserService>();
        var countryServiceMock = new Mock<ICountryService>();

        var controller = new AuthController(
            personServiceMock.Object,
            userServiceMock.Object,
            countryServiceMock.Object);

        var request = new LoginRequest
        {
            EmailOrUsername = "test@test.com",
            Password = "correctPassword"
        };

        // Create a real BCrypt hash for another password
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword("correctPassword");

        var person = new Person
        {
            Grade = new Grade { GradeName = "Employee" },
            Email = "test@test.com",
            Employee = new Employee
            {
                Password = hashedPassword,
                Status = new PeopleStatus
                {
                    StatusName = "Inactive",
                    Description = "Your account is inactive"
                }
            }
        };

        personServiceMock
            .Setup(x => x.GetPersonByEmailAsync(request.EmailOrUsername))
            .ReturnsAsync(person);

        // Act
        var result = await controller.Login(request);

        // Assert
        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal(person.Employee.Status.Description, unauthorized.Value);
    }

    [Fact]
    public async Task Login_WhenJwtSecretIsMissing_ThrowsInvalidOperationException()
    {
        // Arrange
        var originalSecret = Environment.GetEnvironmentVariable("JWT_SECRET_KEY");

        try
        {
            Environment.SetEnvironmentVariable("JWT_SECRET_KEY", null);

            var personServiceMock = new Mock<IPersonService>();
            var userServiceMock = new Mock<IUserService>();
            var countryServiceMock = new Mock<ICountryService>();

            var controller = new AuthController(
                personServiceMock.Object,
                userServiceMock.Object,
                countryServiceMock.Object);

            var request = new LoginRequest
            {
                EmailOrUsername = "user123",
                Password = "correctPassword"
            };

            var hashedPassword =
                BCrypt.Net.BCrypt.HashPassword("correctPassword");

            var user = new User
            {
                UserId = 1,
                UserName = request.EmailOrUsername,
                Password = hashedPassword,
                Person = new Person
                {
                    Email = "email@test.com",
                    Grade = new Grade { GradeName = "Customer" }
                }
            };

            personServiceMock
                .Setup(x => x.GetPersonByEmailAsync(request.EmailOrUsername))
                .ReturnsAsync((Person?)null);

            userServiceMock
                .Setup(x => x.GetUserByUserNameAsync(request.EmailOrUsername))
                .ReturnsAsync(user);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => controller.Login(request));

            Assert.Equal("JWT secret key is missing.", exception.Message);
        }
        finally
        {
            // Restore the original environment variable
            Environment.SetEnvironmentVariable(
                "JWT_SECRET_KEY",
                originalSecret);
        }
    }
    [Fact]
    public async Task Login_WhenActiveCustomerLogsInWithEmail_ReturnsOk()
    {
        // Arrange
        var personServiceMock = new Mock<IPersonService>();
        var userServiceMock = new Mock<IUserService>();
        var countryServiceMock = new Mock<ICountryService>();

        var controller = new AuthController(
            personServiceMock.Object,
            userServiceMock.Object,
            countryServiceMock.Object);

        var request = new LoginRequest
        {
            EmailOrUsername = "customer@test.com",
            Password = "correctPassword"
        };

        var hashedPassword = BCrypt.Net.BCrypt.HashPassword("correctPassword");

        var person = new Person
        {
            Email = request.EmailOrUsername,
            Grade = new Grade { GradeName = "Customer" },
            User = new User
            {
                UserId = 1,
                Password = hashedPassword,
                Status = new PeopleStatus
                {
                    StatusName = "Active"
                }
            }
        };

        personServiceMock
            .Setup(x => x.GetPersonByEmailAsync(request.EmailOrUsername))
            .ReturnsAsync(person);

        // Act
        var result = await controller.Login(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task Login_WhenActiveEmployeeLogsInWithEmail_ReturnsOk()
    {
        // Arrange
        var personServiceMock = new Mock<IPersonService>();
        var userServiceMock = new Mock<IUserService>();
        var countryServiceMock = new Mock<ICountryService>();

        var controller = new AuthController(
            personServiceMock.Object,
            userServiceMock.Object,
            countryServiceMock.Object);

        var request = new LoginRequest
        {
            EmailOrUsername = "employee@test.com",
            Password = "correctPassword"
        };

        var hashedPassword = BCrypt.Net.BCrypt.HashPassword("correctPassword");

        var person = new Person
        {
            Email = request.EmailOrUsername,
            Grade = new Grade { GradeName = "Employee" },
            Employee = new Employee
            {
                EmployeeId = 1,
                Password = hashedPassword,
                Status = new PeopleStatus
                {
                    StatusName = "Active"
                }
            }
        };

        personServiceMock
            .Setup(x => x.GetPersonByEmailAsync(request.EmailOrUsername))
            .ReturnsAsync(person);

        // Act
        var result = await controller.Login(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task Login_WhenActiveUserLogsInWithUsername_ReturnsOk()
    {
        // Arrange
        var personServiceMock = new Mock<IPersonService>();
        var userServiceMock = new Mock<IUserService>();
        var countryServiceMock = new Mock<ICountryService>();

        var controller = new AuthController(
            personServiceMock.Object,
            userServiceMock.Object,
            countryServiceMock.Object);

        var request = new LoginRequest
        {
            EmailOrUsername = "user123",
            Password = "correctPassword"
        };

        var hashedPassword = BCrypt.Net.BCrypt.HashPassword("correctPassword");

        var user = new User
        {
            UserId = 1,
            UserName = request.EmailOrUsername,
            Password = hashedPassword,
            Person = new Person
            {
                Email = "email@test.com",
                Grade = new Grade { GradeName = "Customer" }
            }
        };

        personServiceMock
            .Setup(x => x.GetPersonByEmailAsync(request.EmailOrUsername))
            .ReturnsAsync((Person?)null);

        userServiceMock
            .Setup(x => x.GetUserByUserNameAsync(request.EmailOrUsername))
            .ReturnsAsync(user);

        // Act
        var result = await controller.Login(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }
}
