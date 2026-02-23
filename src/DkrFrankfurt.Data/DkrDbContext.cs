using DkrFrankfurt.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace DkrFrankfurt.Data;

public class DkrDbContext : DbContext
{
    public DkrDbContext(DbContextOptions<DkrDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Facility> Facilities => Set<Facility>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<EmergencyEvent> EmergencyEvents => Set<EmergencyEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Client
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasIndex(e => e.ClientUuid).IsUnique();
            entity.HasOne(e => e.Facility)
                  .WithMany(f => f.RegisteredClients)
                  .HasForeignKey(e => e.FacilityId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Session
        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasOne(e => e.Client)
                  .WithMany(c => c.Sessions)
                  .HasForeignKey(e => e.ClientId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Facility)
                  .WithMany(f => f.Sessions)
                  .HasForeignKey(e => e.FacilityId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // EmergencyEvent
        modelBuilder.Entity<EmergencyEvent>(entity =>
        {
            entity.HasOne(e => e.Session)
                  .WithMany(s => s.Emergencies)
                  .HasForeignKey(e => e.SessionId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed: Die 4 Frankfurter Einrichtungen
        modelBuilder.Entity<Facility>().HasData(
            new Facility { Id = 1, Name = "Elbestrasse", Address = "Elbestrasse 28, 60329 Frankfurt", Capacity = 12, OpeningTime = new TimeOnly(8, 0), ClosingTime = new TimeOnly(22, 0) },
            new Facility { Id = 2, Name = "Eastside", Address = "Schielestrasse 22, 60314 Frankfurt", Capacity = 10, OpeningTime = new TimeOnly(9, 0), ClosingTime = new TimeOnly(21, 0) },
            new Facility { Id = 3, Name = "La Strada", Address = "Moselstrasse 1, 60329 Frankfurt", Capacity = 8, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(18, 0) },
            new Facility { Id = 4, Name = "Niddastrasse", Address = "Niddastrasse 49, 60329 Frankfurt", Capacity = 15, OpeningTime = new TimeOnly(7, 0), ClosingTime = new TimeOnly(23, 0) }
        );
    }
}
