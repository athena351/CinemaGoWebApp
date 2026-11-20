using AutoMapper;
using CinemaGoEF.Application.Services.Implementations;
using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Enums;
using CinemaGoEF.Core.Interfaces;
using CinemaGoEF.Core.Models.DTOs.UserDTOs;
using CinemaGoEF.Core.Models.Entities;
using Moq;
using Xunit;
using Assert = Xunit.Assert;

namespace CinemaGoEF.Tests.ServiceTests;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepository;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IPasswordHasher> _passwordHasher;
    private readonly Mock<IEmailService> _emailService;
    private readonly Mock<IMapper> _mapper;

    private readonly UserService _userService;

    public UserServiceTests()
    {
        _userRepository = new Mock<IUserRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _passwordHasher = new Mock<IPasswordHasher>();
        _emailService = new Mock<IEmailService>();
        _mapper = new Mock<IMapper>();

        _userService = new UserService(
            _userRepository.Object,
            _unitOfWork.Object,
            _passwordHasher.Object,
            _emailService.Object,
            _mapper.Object);
    }

    private User CreateUser()
    {
        return new User
        {
            Id = 1,
            Username = "testuser",
            Email = "test@gmail.com",
            Password = "hashedpassword",
            Balance = 100,
            Role = USER_ROLE.Customer,
            IsEmailVerified = true
        };
    }

    private UserDto CreateUserDto()
    {
        return new UserDto
        {
            Id = 1,
            Username = "testuser",
            Email = "test@gmail.com",
            Balance = 100,
            Role = USER_ROLE.Customer
        };
    }

    [Fact]
    public async Task Register_RegistersUserSuccessfully()
    {
        CreateUserDto userDto = new CreateUserDto
        {
            Username = "newuser",
            Email = "new@gmail.com",
            Password = "password123"
        };

        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User>());

        _passwordHasher
            .Setup(p => p.HashPassword("password123"))
            .Returns("hashedpassword");

        _userRepository
            .Setup(r => r.AddUser(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        _unitOfWork
            .Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        _emailService
            .Setup(e => e.SendEmail(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        await _userService.Register(userDto);

        _userRepository.Verify(
            r => r.AddUser(It.Is<User>(u =>
                u.Username == "newuser" &&
                u.Email == "new@gmail.com" &&
                u.Password == "hashedpassword" &&
                u.Role == USER_ROLE.Customer &&
                u.IsEmailVerified == false)),
            Times.Once);

        _unitOfWork.Verify(
            u => u.SaveChangesAsync(),
            Times.Once);

        _emailService.Verify(e => e.SendEmail(
                "new@gmail.com",
                "CinemaGo Email Verification",
                It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public async Task Register_ThrowsExceptionWhenUsernameIsEmpty()
    {
        CreateUserDto userDto = new CreateUserDto
        {
            Username = "",
            Email = "test@gmail.com",
            Password = "password123"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _userService.Register(userDto));
    }

    [Fact]
    public async Task Register_ThrowsExceptionWhenEmailIsEmpty()
    {
        CreateUserDto userDto = new CreateUserDto
        {
            Username = "testuser",
            Email = "",
            Password = "password123"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.Register(userDto));
    }

    [Fact]
    public async Task Register_ThrowsExceptionWhenPasswordIsEmpty()
    {
        CreateUserDto userDto = new CreateUserDto
        {
            Username = "testuser",
            Email = "test@gmail.com",
            Password = ""
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.Register(userDto));
    }

    [Fact]
    public async Task Register_ThrowsExceptionWhenEmailAlreadyExists()
    {
        User user = CreateUser();

        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User> { user });

        CreateUserDto userDto = new CreateUserDto
        {
            Username = "newuser",
            Email = "TEST@GMAIL.COM",
            Password = "password123"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.Register(userDto));
    }

    [Fact]
    public async Task Register_ThrowsExceptionWhenUsernameAlreadyExists()
    {
        User user = CreateUser();

        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User> { user });

        CreateUserDto userDto = new CreateUserDto
        {
            Username = "TESTUSER",
            Email = "new@gmail.com",
            Password = "password123"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.Register(userDto));
    }

    [Fact]
    public async Task VerifyRegistration_VerifiesUserSuccessfully()
    {
        User user = new User
        {
            Id = 1,
            Username = "testuser",
            Email = "test@gmail.com",
            Password = "hashedpassword",
            VerificationCode = "1234",
            VerificationCodeExpiry = DateTime.Now.AddMinutes(5),
            IsEmailVerified = false
        };

        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User> { user });

        _userRepository
            .Setup(r => r.UpdateUser(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        _unitOfWork
            .Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        await _userService.VerifyRegistration("test@gmail.com", "1234");

        Assert.True(user.IsEmailVerified);
        Assert.Null(user.VerificationCode);
        Assert.Null(user.VerificationCodeExpiry);

        _userRepository.Verify(
            r => r.UpdateUser(user),
            Times.Once);
    }

    [Fact]
    public async Task VerifyRegistration_ThrowsExceptionWhenUserDoesNotExist()
    {
        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User>());

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.VerifyRegistration("unknown@gmail.com", "1234"));
    }

    [Fact]
    public async Task VerifyRegistration_ThrowsExceptionWhenEmailAlreadyVerified()
    {
        User user = CreateUser();

        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User> { user });

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.VerifyRegistration("test@gmail.com", "1234"));
    }

    [Fact]
    public async Task VerifyRegistration_ThrowsExceptionWhenCodeIsIncorrect()
    {
        User user = new User
        {
            Email = "test@gmail.com",
            VerificationCode = "1234",
            VerificationCodeExpiry = DateTime.Now.AddMinutes(5),
            IsEmailVerified = false
        };

        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User> { user });

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.VerifyRegistration("test@gmail.com", "9999"));
    }

    [Fact]
    public async Task VerifyRegistration_ThrowsExceptionWhenCodeIsExpired()
    {
        User user = new User
        {
            Email = "test@gmail.com",
            VerificationCode = "1234",
            VerificationCodeExpiry = DateTime.Now.AddMinutes(-5),
            IsEmailVerified = false
        };

        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User> { user });

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.VerifyRegistration("test@gmail.com", "1234"));
    }

    [Fact]
    public async Task Login_ReturnsUserDtoWhenCredentialsAreCorrect()
    {
        User user = CreateUser();
        UserDto userDto = CreateUserDto();

        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User> { user });

        _passwordHasher
            .Setup(p => p.VerifyPassword("password123", "hashedpassword"))
            .Returns(true);

        _mapper
            .Setup(m => m.Map<UserDto>(user))
            .Returns(userDto);

        UserDto? result = await _userService.Login("testuser", "password123");

        Assert.NotNull(result);
        Assert.Equal(userDto.Username, result.Username);
        Assert.Equal(userDto.Email, result.Email);
    }

    [Fact]
    public async Task Login_ThrowsExceptionWhenUserDoesNotExist()
    {
        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User>());

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.Login("unknown", "password123"));
    }

    [Fact]
    public async Task Login_ThrowsExceptionWhenEmailIsNotVerified()
    {
        User user = CreateUser();
        user.IsEmailVerified = false;

        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User> { user });

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.Login("testuser", "password123"));
    }

    [Fact]
    public async Task Login_ThrowsExceptionWhenPasswordIsIncorrect()
    {
        User user = CreateUser();

        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User> { user });

        _passwordHasher
            .Setup(p => p.VerifyPassword("wrongpassword", "hashedpassword"))
            .Returns(false);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.Login("testuser", "wrongpassword"));
    }

    [Fact]
    public async Task GetUserById_ReturnsUserDto()
    {
        User user = CreateUser();
        UserDto userDto = CreateUserDto();

        _userRepository
            .Setup(r => r.GetUserById(1))
            .ReturnsAsync(user);

        _mapper
            .Setup(m => m.Map<UserDto>(user))
            .Returns(userDto);

        UserDto? result = await _userService.GetUserById(1);

        Assert.NotNull(result);
        Assert.Equal(userDto.Id, result.Id);
    }

    [Fact]
    public async Task GetUserById_ReturnsNullWhenUserDoesNotExist()
    {
        _userRepository
            .Setup(r => r.GetUserById(999))
            .ReturnsAsync((User?)null);

        UserDto? result = await _userService.GetUserById(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllUsers_ReturnsUserDtos()
    {
        List<User> users = new List<User> { CreateUser() };
        List<UserDto> userDtos = new List<UserDto> { CreateUserDto() };

        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(users);

        _mapper
            .Setup(m => m.Map<ICollection<UserDto>>(users))
            .Returns(userDtos);

        ICollection<UserDto> result = await _userService.GetAllUsers();

        Assert.Single(result);
        Assert.Equal("testuser", result.First().Username);
    }

    [Fact]
    public async Task MakeAdmin_ChangesUserRoleToAdmin()
    {
        User user = CreateUser();

        _userRepository
            .Setup(r => r.GetUserById(1))
            .ReturnsAsync(user);

        _userRepository
            .Setup(r => r.UpdateUser(user))
            .Returns(Task.CompletedTask);

        _unitOfWork
            .Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        await _userService.MakeAdmin(1);

        Assert.Equal(USER_ROLE.Admin, user.Role);

        _userRepository.Verify(r => r.UpdateUser(user), Times.Once);
    }

    [Fact]
    public async Task MakeAdmin_ThrowsExceptionWhenUserDoesNotExist()
    {
        _userRepository
            .Setup(r => r.GetUserById(999))
            .ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.MakeAdmin(999));
    }

    [Fact]
    public async Task RemoveAdmin_ChangesUserRoleToCustomer()
    {
        User user = CreateUser();
        user.Role = USER_ROLE.Admin;

        _userRepository
            .Setup(r => r.GetUserById(1))
            .ReturnsAsync(user);

        _userRepository
            .Setup(r => r.UpdateUser(user))
            .Returns(Task.CompletedTask);

        _unitOfWork
            .Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        await _userService.RemoveAdmin(1);

        Assert.Equal(USER_ROLE.Customer, user.Role);
    }

    [Fact]
    public async Task RemoveAdmin_ThrowsExceptionWhenUserDoesNotExist()
    {
        _userRepository
            .Setup(r => r.GetUserById(999))
            .ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.RemoveAdmin(999));
    }

    [Fact]
    public async Task RemoveAdmin_ThrowsExceptionWhenUserIsNotAdmin()
    {
        User user = CreateUser();

        _userRepository.Setup(r => r.GetUserById(1)).ReturnsAsync(user);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.RemoveAdmin(1));
    }

    [Fact]
    public async Task AddBalance_IncreasesUserBalance()
    {
        User user = CreateUser();

        _userRepository
            .Setup(r => r.GetUserById(1))
            .ReturnsAsync(user);

        _userRepository
            .Setup(r => r.UpdateUser(user))
            .Returns(Task.CompletedTask);

        _unitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        await _userService.AddBalance(1, 50);

        Assert.Equal(150, user.Balance);
    }

    [Fact]
    public async Task AddBalance_ThrowsExceptionWhenAmountIsZeroOrNegative()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.AddBalance(1, 0));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.AddBalance(1, -10));
    }

    [Fact]
    public async Task AddBalance_ThrowsExceptionWhenUserDoesNotExist()
    {
        _userRepository.Setup(r => r.GetUserById(999)).ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.AddBalance(999, 50));
    }

    [Fact]
    public async Task GetBalance_ReturnsUserBalance()
    {
        User user = CreateUser();

        _userRepository.Setup(r => r.GetUserById(1)).ReturnsAsync(user);

        decimal result = await _userService.GetBalance(1);

        Assert.Equal(100, result);
    }

    [Fact]
    public async Task GetBalance_ThrowsExceptionWhenUserDoesNotExist()
    {
        _userRepository
            .Setup(r => r.GetUserById(999))
            .ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.GetBalance(999));
    }

    [Fact]
    public async Task UpdateUser_UpdatesUserData()
    {
        User user = CreateUser();

        UpdateUserDto userDto = new UpdateUserDto
        {
            Username = "updateduser",
            Email = "updated@gmail.com"
        };

        _userRepository
            .Setup(r => r.GetUserById(1))
            .ReturnsAsync(user);

        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User> { user });

        _userRepository
            .Setup(r => r.UpdateUser(user))
            .Returns(Task.CompletedTask);

        _unitOfWork
            .Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);

        await _userService.UpdateUser(1, userDto);

        Assert.Equal("updateduser", user.Username);
        Assert.Equal("updated@gmail.com", user.Email);
    }

    [Fact]
    public async Task UpdateUser_ThrowsExceptionWhenUserDoesNotExist()
    {
        _userRepository
            .Setup(r => r.GetUserById(999))
            .ReturnsAsync((User?)null);

        UpdateUserDto userDto = new UpdateUserDto
        {
            Username = "updateduser",
            Email = "updated@gmail.com"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.UpdateUser(999, userDto));
    }

    [Fact]
    public async Task UpdateUser_ThrowsExceptionWhenEmailAlreadyExists()
    {
        User user = CreateUser();

        User anotherUser = new User
        {
            Id = 2,
            Username = "anotheruser",
            Email = "another@gmail.com"
        };

        _userRepository
            .Setup(r => r.GetUserById(1))
            .ReturnsAsync(user);

        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User> { user, anotherUser });

        UpdateUserDto userDto = new UpdateUserDto
        {
            Username = "updateduser",
            Email = "another@gmail.com"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.UpdateUser(1, userDto));
    }

    [Fact]
    public async Task UpdateUser_ThrowsExceptionWhenUsernameAlreadyExists()
    {
        User user = CreateUser();

        User anotherUser = new User
        {
            Id = 2,
            Username = "anotheruser",
            Email = "another@gmail.com"
        };

        _userRepository
            .Setup(r => r.GetUserById(1))
            .ReturnsAsync(user);

        _userRepository
            .Setup(r => r.GetAllUsers())
            .ReturnsAsync(new List<User> { user, anotherUser });

        UpdateUserDto userDto = new UpdateUserDto
        {
            Username = "anotheruser",
            Email = "updated@gmail.com"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _userService.UpdateUser(1, userDto));
    }
}
