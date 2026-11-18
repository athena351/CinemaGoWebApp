using CinemaGoEF.Application.Email;
using CinemaGoEF.Application.Services.Implementations;
using CinemaGoEF.Application.Services.Interfaces;
using CinemaGoEF.Core.Interfaces;
using CinemaGoEF.Infrastructure.Data;
using CinemaGoEF.Infrastructure.Repositories;
using CinemaGoEF.UI.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AutoMapper;
using CinemaGoEF.Core.Enums;
using CinemaGoEF.Core.Models.Entities;
using CinemaGoEF.UI.Menus;

namespace CinemaGoEF.UI.Connection;

public class App
{
    private readonly ServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;

    public App()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();
        
        _configuration = configuration;

        ServiceCollection services = new ServiceCollection();
        
        services.AddSingleton<IConfiguration>(configuration);

        string connectionString = configuration.GetConnectionString("DefaultConnection")
                                  ?? throw new InvalidOperationException("Connection string was not found.");

        services.AddDbContext<CinemaGoDbContext>(options => options.UseSqlServer(connectionString));

        
        services.AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());

        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IHallRepository, HallRepository>();
        services.AddScoped<IMovieRepository, MovieRepository>();
        services.AddScoped<ISeatRepository, SeatRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IMovieService, MovieService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IEmailService, EmailService>();

        services.AddTransient<ExceptionHandler>();
        services.AddTransient<MainMenu>();
        services.AddTransient<CustomerMenu>();
        services.AddTransient<AdminMenu>();
        services.AddTransient<SuperUserMenu>();

        services.AddLogging();

        _serviceProvider = services.BuildServiceProvider();
    }


    public async Task Run()
    {
        await CreateSuperUser();
        await CreateHalls();

        using IServiceScope scope = _serviceProvider.CreateScope();

        MainMenu mainMenu = scope.ServiceProvider.GetRequiredService<MainMenu>();

        await mainMenu.Show();
    }

    
    private async Task CreateSuperUser()
    {
        using IServiceScope scope = _serviceProvider.CreateScope();

        IUserRepository userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        IPasswordHasher passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        IUnitOfWork unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        ICollection<User> users = await userRepository.GetAllUsers();

        bool superUserExists = users.Any(u => u.Role == USER_ROLE.SuperUser);

        if (superUserExists)
        {
            return;
        }

        string username = _configuration["SuperUserSettings:Username"] ?? throw new InvalidOperationException("SuperUser username is missing.");

        string email = _configuration["SuperUserSettings:Email"] ?? throw new InvalidOperationException("SuperUser email is missing.");

        string password = _configuration["SuperUserSettings:Password"] ?? throw new InvalidOperationException("SuperUser password is missing.");

        bool usernameExists = users.Any(u => u.Username.ToLower() == username.ToLower());

        bool emailExists = users.Any(u => u.Email.ToLower() == email.ToLower());

        if (usernameExists || emailExists)
        {
            throw new InvalidOperationException("SuperUser username or email is already used by another account.");
        }

        User superUser = new User
        {
            Username = username,
            Email = email,
            Password = passwordHasher.HashPassword(password),
            Balance = 0,
            Role = USER_ROLE.SuperUser,
            IsEmailVerified = true
        };

        await userRepository.AddUser(superUser);

        await unitOfWork.SaveChangesAsync();
    }
    
    
    private async Task CreateHalls()
    {
        using IServiceScope scope = _serviceProvider.CreateScope();

        CinemaGoDbContext context = scope.ServiceProvider.GetRequiredService<CinemaGoDbContext>();

        bool hallsExist = await context.Halls.AnyAsync();

        if (hallsExist)
        {
            return;
        }

        List<Hall> halls = new List<Hall>();

        Hall hall1 = new Hall { Name = "Hall 1" };
        Hall hall2 = new Hall { Name = "Hall 2" };
        Hall vipHall = new Hall { Name = "VIP Hall" };

        for (int row = 1; row <= 5; row++)
        {
            for (int number = 1; number <= 10; number++)
            {
                hall1.Seats.Add(new Seat
                {
                    Row = row,
                    Number = number,
                    SeatType = SEAT_TYPE.Standard
                });

                hall2.Seats.Add(new Seat
                {
                    Row = row,
                    Number = number,
                    SeatType = SEAT_TYPE.Standard
                });

                vipHall.Seats.Add(new Seat
                {
                    Row = row,
                    Number = number,
                    SeatType = SEAT_TYPE.Vip
                });
            }
        }

        halls.Add(hall1);
        halls.Add(hall2);
        halls.Add(vipHall);

        await context.Halls.AddRangeAsync(halls);
        await context.SaveChangesAsync();
    }

}
