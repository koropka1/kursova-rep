using AutoSchedule.Api.Domain.Entities;
using AutoSchedule.Api.Infrastructure.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AutoSchedule.Api.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await dbContext.Database.MigrateAsync();

        var roles = new[] { "Admin", "Teacher", "Student" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        const string adminEmail = "admin@autoschedule.local";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "Admin123!");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (!await dbContext.TimeSlots.AnyAsync())
        {
            var slots = new List<TimeSlot>();
            for (var day = DayOfWeek.Monday; day <= DayOfWeek.Friday; day++)
            {
                for (var lessonNo = 1; lessonNo <= 6; lessonNo++)
                {
                    slots.Add(new TimeSlot { DayOfWeek = day, LessonNumber = lessonNo });
                }
            }
            await dbContext.TimeSlots.AddRangeAsync(slots);
        }

        if (!await dbContext.Teachers.AnyAsync())
        {
            await dbContext.Teachers.AddRangeAsync(
                new Teacher { Name = "Dr. Ivan Petrov" },
                new Teacher { Name = "Dr. Olena Kovalenko" });
        }

        if (!await dbContext.StudentGroups.AnyAsync())
        {
            await dbContext.StudentGroups.AddRangeAsync(
                new StudentGroup { Name = "CS-101" },
                new StudentGroup { Name = "CS-102" });
        }

        if (!await dbContext.Subjects.AnyAsync())
        {
            await dbContext.Subjects.AddRangeAsync(
                new Subject { Name = "Algorithms" },
                new Subject { Name = "Databases" });
        }

        if (!await dbContext.Rooms.AnyAsync())
        {
            await dbContext.Rooms.AddRangeAsync(
                new Room { Capacity = 30 },
                new Room { Capacity = 40 });
        }

        await dbContext.SaveChangesAsync();

        if (!await dbContext.Lessons.AnyAsync())
        {
            var subject1 = await dbContext.Subjects.OrderBy(x => x.Id).FirstAsync();
            var subject2 = await dbContext.Subjects.OrderBy(x => x.Id).Skip(1).FirstAsync();
            var teacher1 = await dbContext.Teachers.OrderBy(x => x.Id).FirstAsync();
            var teacher2 = await dbContext.Teachers.OrderBy(x => x.Id).Skip(1).FirstAsync();
            var group1 = await dbContext.StudentGroups.OrderBy(x => x.Id).FirstAsync();
            var group2 = await dbContext.StudentGroups.OrderBy(x => x.Id).Skip(1).FirstAsync();

            await dbContext.Lessons.AddRangeAsync(
                new Lesson { SubjectId = subject1.Id, TeacherId = teacher1.Id, GroupId = group1.Id, HoursPerWeek = 3 },
                new Lesson { SubjectId = subject2.Id, TeacherId = teacher2.Id, GroupId = group1.Id, HoursPerWeek = 2 },
                new Lesson { SubjectId = subject1.Id, TeacherId = teacher2.Id, GroupId = group2.Id, HoursPerWeek = 2 },
                new Lesson { SubjectId = subject2.Id, TeacherId = teacher1.Id, GroupId = group2.Id, HoursPerWeek = 3 });

            await dbContext.SaveChangesAsync();
        }
    }
}
