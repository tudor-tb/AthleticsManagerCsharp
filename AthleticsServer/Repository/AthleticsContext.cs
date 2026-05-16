using System;
using System.Configuration;
using Microsoft.EntityFrameworkCore;
using AthleticsModel.Domain;
using Microsoft.Extensions.Logging;

namespace AthleticsServer.Repository;

public class AthleticsContext : DbContext
{
    public DbSet<Participant> Participants { get; set; }
    public DbSet<TrackEvent> TrackEvents { get; set; }
    public DbSet<Registration> Registrations { get; set; }

    public AthleticsContext()
    { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["TrackEventDB"]?.ConnectionString;
            optionsBuilder.UseSqlite(connectionString);
            optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Registration>()
            .HasOne(r => r.Participant)
            .WithMany(p => p.Registrations)
            .HasForeignKey(r => r.ParticipantId);

        modelBuilder.Entity<Registration>()
            .HasOne(r => r.TrackEvent)
            .WithMany(te => te.Registrations)
            .HasForeignKey(r => r.TrackEventId);
    }
}