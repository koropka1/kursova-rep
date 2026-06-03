using AutoSchedule.Api.Domain.Entities;
using AutoSchedule.Api.Infrastructure.Auth;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AutoSchedule.Api.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<StudentGroup> StudentGroups => Set<StudentGroup>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<TimeSlot> TimeSlots => Set<TimeSlot>();
    public DbSet<ScheduleEntry> ScheduleEntries => Set<ScheduleEntry>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Teacher>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
        });

        builder.Entity<StudentGroup>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
        });

        builder.Entity<Subject>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
        });

        builder.Entity<Room>(entity =>
        {
            entity.Property(x => x.Capacity).IsRequired();
        });

        builder.Entity<Lesson>(entity =>
        {
            entity.Property(x => x.HoursPerWeek).IsRequired();
            entity.HasOne(x => x.Subject).WithMany(x => x.Lessons).HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Teacher).WithMany(x => x.Lessons).HasForeignKey(x => x.TeacherId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Group).WithMany(x => x.Lessons).HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<TimeSlot>(entity =>
        {
            entity.Property(x => x.DayOfWeek).IsRequired();
            entity.Property(x => x.LessonNumber).IsRequired();
            entity.HasIndex(x => new { x.DayOfWeek, x.LessonNumber }).IsUnique();
        });

        builder.Entity<ScheduleEntry>(entity =>
        {
            entity.HasOne(x => x.Lesson).WithMany(x => x.ScheduleEntries).HasForeignKey(x => x.LessonId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.TimeSlot).WithMany(x => x.ScheduleEntries).HasForeignKey(x => x.TimeSlotId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Room).WithMany(x => x.ScheduleEntries).HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.TimeSlotId, x.RoomId }).IsUnique();
        });
    }
}
