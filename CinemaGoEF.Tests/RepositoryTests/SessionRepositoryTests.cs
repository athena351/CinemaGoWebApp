using CinemaGoEF.Core.Models.Entities;
using CinemaGoEF.Infrastructure.Data;
using CinemaGoEF.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Assert = Xunit.Assert;

namespace CinemaGoEF.Tests.RepositoryTests;

public class SessionRepositoryTests
{
    private CinemaGoDbContext CreateContext()
    {
        DbContextOptions<CinemaGoDbContext> options = new DbContextOptionsBuilder<CinemaGoDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        return new CinemaGoDbContext(options);
    }

    private Session CreateSession()
    {
        return new Session
        {
            MovieId = 1,
            HallId = 1,
            StartTime = new DateTime(2026, 12, 1, 18, 0, 0),
            StandardPrice = 15,
            VipPrice = 25
        };
    }

    [Fact]
    public async Task GetAllSessions_ReturnsAllSessions()
    {
        using CinemaGoDbContext context = CreateContext();
        SessionRepository repository = new SessionRepository(context);

        context.Sessions.Add(CreateSession());
        context.Sessions.Add(new Session
        {
            MovieId = 2,
            HallId = 2,
            StartTime = new DateTime(2026, 12, 1, 20, 0, 0),
            StandardPrice = 20,
            VipPrice = 30
        });

        await context.SaveChangesAsync();

        ICollection<Session> sessions = await repository.GetAllSessions();

        Assert.Equal(2, sessions.Count);
    }

    [Fact]
    public async Task GetSessionById_ReturnsCorrectSession()
    {
        using CinemaGoDbContext context = CreateContext();

        Session session = CreateSession();
        context.Sessions.Add(session);
        await context.SaveChangesAsync();

        SessionRepository repository = new SessionRepository(context);

        Session? result = await repository.GetSessionById(session.Id);

        Assert.NotNull(result);
        Assert.Equal(session.Id, result.Id);
        Assert.Equal(session.MovieId, result.MovieId);
        Assert.Equal(session.HallId, result.HallId);
    }

    [Fact]
    public async Task GetSessionById_ReturnsNullWhenSessionDoesNotExist()
    {
        using CinemaGoDbContext context = CreateContext();
        SessionRepository repository = new SessionRepository(context);

        Session? result = await repository.GetSessionById(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddSession_AddsSessionToDatabase()
    {
        using CinemaGoDbContext context = CreateContext();
        SessionRepository repository = new SessionRepository(context);

        Session session = CreateSession();

        await repository.AddSession(session);
        await context.SaveChangesAsync();

        Session? result = await context.Sessions.FindAsync(session.Id);

        Assert.NotNull(result);
        Assert.Equal(session.MovieId, result.MovieId);
        Assert.Equal(session.HallId, result.HallId);
        Assert.Equal(session.StandardPrice, result.StandardPrice);
    }

    [Fact]
    public async Task UpdateSession_UpdatesSessionData()
    {
        using CinemaGoDbContext context = CreateContext();

        Session session = CreateSession();
        context.Sessions.Add(session);
        await context.SaveChangesAsync();

        SessionRepository repository = new SessionRepository(context);

        session.StandardPrice = 20;
        session.VipPrice = 35;

        await repository.UpdateSession(session);
        await context.SaveChangesAsync();

        Session? result = await context.Sessions.FindAsync(session.Id);

        Assert.NotNull(result);
        Assert.Equal(20, result.StandardPrice);
        Assert.Equal(35, result.VipPrice);
    }

    [Fact]
    public async Task DeleteSession_DeletesExistingSession()
    {
        using CinemaGoDbContext context = CreateContext();

        Session session = CreateSession();
        context.Sessions.Add(session);
        await context.SaveChangesAsync();

        SessionRepository repository = new SessionRepository(context);

        await repository.DeleteSession(session.Id);
        await context.SaveChangesAsync();

        Session? result = await context.Sessions.FindAsync(session.Id);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteSession_DoesNothingWhenSessionDoesNotExist()
    {
        using CinemaGoDbContext context = CreateContext();
        SessionRepository repository = new SessionRepository(context);

        await repository.DeleteSession(999);
        await context.SaveChangesAsync();

        Assert.Empty(await context.Sessions.ToListAsync());
    }
}
