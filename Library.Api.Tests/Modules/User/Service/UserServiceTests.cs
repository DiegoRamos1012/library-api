using Library.Api.Config.Security;
using Library.Api.Modules.Users;
using Library.Api.Modules.Users.Domain.Enums;
using Library.Api.Modules.Users.Dtos.Request;
using Library.Api.Modules.Users.Repositories;
using Library.Api.Modules.Users.Services;
using Moq;
using Xunit.Abstractions;

namespace Library.Api.Tests.Modules.User.Service;


public class UserServiceTests
{
    private readonly ITestOutputHelper _output;
    private readonly Mock<IUserRepository> _repositoryMock;
    private readonly UserService _service;
    
    public UserServiceTests(ITestOutputHelper output)
    {
        _output = output;
        
        _repositoryMock = new Mock<IUserRepository>();
        
        var passwordHasher = new PasswordHasher();

        _service = new UserService(_repositoryMock.Object, passwordHasher);
    }

    [Fact]
    public async Task CreateAsync_ValidReq_ReturnsCreatedUser()
    {
        // Arrange
        var request = new CreateUserRequest(
            "John Doe",
            "johndoe@email.com",
            "hashedPassword",
            UserRole.Employee);

        // Prepara o cenário onde o email não está registrado
        _repositoryMock
            .Setup(x => x.ExistsByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(false);
        
        // Act
        var result = await _service.CreateAsync(request);

        // Assert 
        Assert.False(result.IsFailure);

        Assert.Equal(request.FullName, result.Value.FullName);
        Assert.Equal(request.Email, result.Value.Email);
        Assert.NotEqual(request.Password, result.Value.PasswordHash);

        _repositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Api.Modules.Users.Domain.User>()),
            Times.Once
        );
        
        _output.WriteLine("SUCCESS: User created successfully.");
    }
    
    [Fact]
    public async Task CreateAsync_DuplicateEmail_ReturnsFailure()
    {
        // Arrange
        var request = new CreateUserRequest(
            "John Doe",
            "johndoe@email.com",
            "Password123!",
            UserRole.Employee
        );

        _repositoryMock
            .Setup(x => x.ExistsByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.True(result.IsFailure);

        Assert.Equal(
            UserErrors.EmailAlreadyExists.Code,
            result.Error.Code
        );

        _repositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Api.Modules.Users.Domain.User>()),
            Times.Never
        );

        _output.WriteLine("SUCCESS: Duplicate email correctly rejected.");
    }
    
    [Fact]
    public async Task CreateAsync_InvalidName_ReturnsFailure()
    {
        // Arrange
        var request = new CreateUserRequest(
            "",
            "johndoe@email.com",
            "Password123!",
            UserRole.Employee
        );

        _repositoryMock
            .Setup(x => x.ExistsByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.True(result.IsFailure);

        Assert.Equal(
            "USER_INVALID_INPUT",
            result.Error.Code
        );

        _repositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Api.Modules.Users.Domain.User>()),
            Times.Never
        );

        _output.WriteLine("SUCCESS: Invalid user input correctly rejected.");
    }
    
    /* ------------------------------ Get/Find methods ---------------------------------- */

    [Fact]
    public async Task FindAllAsync_ValidPagination_ReturnsUsers()
    {
        // Arrange
        var page = 1;
        var pageSize = 10;
        
        var users = new List<Api.Modules.Users.Domain.User>
        {
            Api.Modules.Users.Domain.User.Create(
                "John Doe",
                "john@email.com",
                "hashedPassword",
                UserRole.Employee
            ),
            Api.Modules.Users.Domain.User.Create(
                "Jane Doe",
                "jane@email.com",
                "hashedPassword",
                UserRole.Employee
            )
        };

        _repositoryMock
            .Setup(x => x.FindAllAsync(
                page,
                pageSize,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(users);

        // Act
        var result = await _service.FindAllAsync(page, pageSize);

        // Assert
        Assert.False(result.IsFailure);
        Assert.Equal(2, result.Value.Count);

        _repositoryMock.Verify(
            x => x.FindAllAsync(
                page,
                pageSize,
                It.IsAny<CancellationToken>()),
            Times.Once
        );

        _output.WriteLine("SUCCESS: Users retrieved successfully.");
    }
}