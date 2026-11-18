using CinemaGoEF.Core.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CinemaGoEF.Infrastructure.Data;

public class CinemaGoDbContext : DbContext
{
    public CinemaGoDbContext(DbContextOptions<CinemaGoDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Hall> Halls { get; set; }
    public DbSet<Seat> Seats { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<StandardTicket> StandardTickets { get; set; }
    public DbSet<VipTicket> VipTickets { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>().ToTable("Users");
        
        modelBuilder.Entity<Ticket>().ToTable("Tickets");
        modelBuilder.Entity<StandardTicket>();
        modelBuilder.Entity<VipTicket>();

        modelBuilder.Entity<Booking>()
            .HasMany(b => b.Seats)
            .WithMany(s => s.Bookings)
            .UsingEntity<Dictionary<string, object>>(
                "BookingSeats",
                j => j
                    .HasOne<Seat>()
                    .WithMany()
                    .HasForeignKey("SeatsId")
                    .OnDelete(DeleteBehavior.NoAction),
                j => j
                    .HasOne<Booking>()
                    .WithMany()
                    .HasForeignKey("BookingsId")
                    .OnDelete(DeleteBehavior.Cascade));

        modelBuilder.Entity<Seat>()
            .HasIndex(s => new { s.HallId, s.Row, s.Number })
            .IsUnique();
        
        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.Seat)
            .WithMany(s => s.Tickets)
            .HasForeignKey(t => t.SeatId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Booking>();

        modelBuilder.Entity<Ticket>()
            .Property(t => t.Price)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Session>()
            .Property(s => s.StandardPrice)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Session>()
            .Property(s => s.VipPrice)
            .HasPrecision(10, 2);

        modelBuilder.Entity<User>()
            .Property(u => u.Balance)
            .HasPrecision(10, 2);
    }
}