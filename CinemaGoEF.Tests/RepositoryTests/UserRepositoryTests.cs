using CinemaGoEF.Core.Enums;
using CinemaGoEF.Core.Models.Entities;
using CinemaGoEF.Infrastructure.Data;
using CinemaGoEF.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Assert = Xunit.Assert;

namespace CinemaGoEF.Tests.RepositoryTests;

public class UserRepositoryTests
{
    private CinemaGoDbContext CreateContext()
    {
        DbContextOptions<CinemaGoDbContext> options =
            new DbContextOptionsBuilder<CinemaGoDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        return new CinemaGoDbContext(options);
    }

    private User CreateUser()
    {
        return new User
        {
            Username = "testuser",
            Email = "test@gmail.com",
            Password = "hashedpassword",
            Balance = 100,
            Role = USER_ROLE.Customer,
            IsEmailVerified = true
        };
    }

    [Fact]
    public async Task GetAllUsers_ReturnsAllUsers()
    {
        using CinemaGoDbContext context = CreateContext();

        UserRepository repository = new UserRepository(context);

        context.Users.Add(CreateUser());

        context.Users.Add(new User
        {
            Username = "testuser2",
            Email = "test2@gmail.com",
            Password = "hashedpassword",
            Balance = 50,
            Role = USER_ROLE.Customer,
            IsEmailVerified = true
        });

        await context.SaveChangesAsync();

        ICollection<User> users = await repository.GetAllUsers();

        Assert.Equal(2, users.Count);
    }

    [Fact]
    public async Task GetUserById_ReturnsCorrectUser()
    {
        using CinemaGoDbContext context = CreateContext();

        User user = CreateUser();

        context.Users.Add(user);
        await context.SaveChangesAsync();

        UserRepository repository = new UserRepository(context);

        User? result = await repository.GetUserById(user.Id);

        Assert.NotNull(result);
        Assert.Equal(user.Username, result.Username);
        Assert.Equal(user.Email, result.Email);
    }

    [Fact]
    public async Task GetUserById_ReturnsNullWhenUserDoesNotExist()
    {
        using CinemaGoDbContext context = CreateContext();

        UserRepository repository = new UserRepository(context);

        User? result = await repository.GetUserById(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddUser_AddsUserToDatabase()
    {
        using CinemaGoDbContext context = CreateContext();

        UserRepository repository = new UserRepository(context);

        User user = CreateUser();

        await repository.AddUser(user);
        await context.SaveChangesAsync();

        User? result = await context.Users.FirstOrDefaultAsync(u => u.Email == user.Email);

        Assert.NotNull(result);
        Assert.Equal(user.Username, result.Username);
    }

    [Fact]
    public async Task UpdateUser_UpdatesUserData()
    {
        using CinemaGoDbContext context = CreateContext();

        User user = CreateUser();

        context.Users.Add(user);
        await context.SaveChangesAsync();

        UserRepository repository = new UserRepository(context);

        user.Username = "updateduser";
        user.Balance = 200;

        await repository.UpdateUser(user);
        await context.SaveChangesAsync();

        User? result = await context.Users.FindAsync(user.Id);

        Assert.NotNull(result);
        Assert.Equal("updateduser", result.Username);
        Assert.Equal(200, result.Balance);
    }

    [Fact]
    public async Task DeleteUser_DeletesExistingUser()
    {
        using CinemaGoDbContext context = CreateContext();

        User user = CreateUser();

        context.Users.Add(user);
        await context.SaveChangesAsync();

        UserRepository repository = new UserRepository(context);

        await repository.DeleteUser(user.Id);
        await context.SaveChangesAsync();

        User? result = await context.Users.FindAsync(user.Id);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteUser_DoesNothingWhenUserDoesNotExist()
    {
        using CinemaGoDbContext context = CreateContext();

        UserRepository repository = new UserRepository(context);

        await repository.DeleteUser(999);
        await context.SaveChangesAsync();

        Assert.Empty(await context.Users.ToListAsync());
    }
}
