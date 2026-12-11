using EventPlanner.Core;
using Microsoft.EntityFrameworkCore;

namespace EventPlanner.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Speaker> Speakers => Set<Speaker>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Participant> Participants => Set<Participant>();
    public DbSet<Registration> Registrations => Set<Registration>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).IsRequired();
            entity.Property(x => x.Description).IsRequired();
            entity.Property(x => x.Category).IsRequired();
        });

        modelBuilder.Entity<Speaker>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).IsRequired();
            entity.Property(x => x.Email).IsRequired();
            entity.Property(x => x.Bio).IsRequired();
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).IsRequired();
            entity.HasOne<Event>().WithMany().HasForeignKey(x => x.EventId);
            entity.HasOne<Speaker>().WithMany().HasForeignKey(x => x.SpeakerId);
        });

        modelBuilder.Entity<Participant>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).IsRequired();
            entity.Property(x => x.Email).IsRequired();
        });

        modelBuilder.Entity<Registration>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.EventId, x.ParticipantId }).IsUnique();
            entity.HasOne<Event>().WithMany().HasForeignKey(x => x.EventId);
            entity.HasOne<Participant>().WithMany().HasForeignKey(x => x.ParticipantId);
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.RegistrationId).IsUnique();
            entity.HasOne<Registration>().WithOne().HasForeignKey<Attendance>(x => x.RegistrationId);
        });

        modelBuilder.Entity<Feedback>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.RegistrationId).IsUnique();
            entity.Property(x => x.Comment).IsRequired();
            entity.ToTable(table => table.HasCheckConstraint(
                "CK_Feedbacks_Rating_Range", "Rating >= 1 AND Rating <= 5"));
            entity.HasOne<Registration>().WithOne().HasForeignKey<Feedback>(x => x.RegistrationId);
        });
    }
}
