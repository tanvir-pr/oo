using Microsoft.EntityFrameworkCore;
using HasanTanvirASP2H.Models;

namespace HasanTanvirASP2H.Data;

public class ExhibitionDbContext : DbContext
{
    public ExhibitionDbContext(DbContextOptions<ExhibitionDbContext> options) : base(options) { }

    public DbSet<Museum> Museums => Set<Museum>();
    public DbSet<Exhibition> Exhibitions => Set<Exhibition>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Museum>().HasData(
            new Museum { Id = 1, Name = "National Museum", MuseumCode = "NAT01" },
            new Museum { Id = 2, Name = "Art Gallery", MuseumCode = "ART02" },
            new Museum { Id = 3, Name = "Science Center", MuseumCode = "SCI03" }
        );

        modelBuilder.Entity<Exhibition>().HasData(
            new Exhibition { Id = 1, Title = "Ancient History", TicketPrice = 2500, DailyCapacity = 100, DurationMinutes = 60, Description = "History exhibition", IsOpen = true, MuseumId = 1 },
            new Exhibition { Id = 2, Title = "Free Entry Day", TicketPrice = 0, DailyCapacity = 150, DurationMinutes = 45, Description = "Free exhibition", IsOpen = true, MuseumId = 1 },
            new Exhibition { Id = 3, Title = "Modern Art", TicketPrice = 3500, DailyCapacity = 80, DurationMinutes = 90, Description = "Contemporary art", IsOpen = true, MuseumId = 2 },
            new Exhibition { Id = 4, Title = "Closed Exhibit", TicketPrice = 2000, DailyCapacity = 50, DurationMinutes = 30, Description = "Temporarily closed", IsOpen = false, MuseumId = 2 },
            new Exhibition { Id = 5, Title = "Space Exploration", TicketPrice = 4000, DailyCapacity = 120, DurationMinutes = 120, Description = "Science show", IsOpen = true, MuseumId = 3 },
            new Exhibition { Id = 6, Title = "Physics Lab", TicketPrice = 1500, DailyCapacity = 60, DurationMinutes = 75, Description = "Interactive lab", IsOpen = false, MuseumId = 3 }
        );
    }
}
