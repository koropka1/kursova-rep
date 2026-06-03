using AutoSchedule.Api.Domain.Entities;
using AutoSchedule.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AutoSchedule.Api.Infrastructure.Repositories;

public interface IScheduleRepository
{
    Task<List<Lesson>> GetLessonsWithRelationsAsync(CancellationToken cancellationToken = default);
    Task<List<TimeSlot>> GetTimeSlotsAsync(CancellationToken cancellationToken = default);
    Task<List<Room>> GetRoomsAsync(CancellationToken cancellationToken = default);
    Task<List<ScheduleEntry>> GetScheduleAsync(CancellationToken cancellationToken = default);
    Task<List<ScheduleEntry>> GetScheduleByTeacherAsync(int teacherId, CancellationToken cancellationToken = default);
    Task<List<ScheduleEntry>> GetScheduleByGroupAsync(int groupId, CancellationToken cancellationToken = default);
    Task<ScheduleEntry?> GetScheduleEntryByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<ScheduleEntry>> GetScheduleForConflictChecksAsync(CancellationToken cancellationToken = default);
    Task ReplaceScheduleAsync(IEnumerable<ScheduleEntry> entries, CancellationToken cancellationToken = default);
    Task UpdateScheduleEntryAsync(ScheduleEntry entry, CancellationToken cancellationToken = default);
}

public class ScheduleRepository : IScheduleRepository
{
    private readonly ApplicationDbContext _dbContext;

    public ScheduleRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Lesson>> GetLessonsWithRelationsAsync(CancellationToken cancellationToken = default)
        => _dbContext.Lessons
            .Include(x => x.Subject)
            .Include(x => x.Teacher)
            .Include(x => x.Group)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public Task<List<TimeSlot>> GetTimeSlotsAsync(CancellationToken cancellationToken = default)
        => _dbContext.TimeSlots.OrderBy(x => x.DayOfWeek).ThenBy(x => x.LessonNumber).AsNoTracking().ToListAsync(cancellationToken);

    public Task<List<Room>> GetRoomsAsync(CancellationToken cancellationToken = default)
        => _dbContext.Rooms.OrderBy(x => x.Id).AsNoTracking().ToListAsync(cancellationToken);

    public Task<List<ScheduleEntry>> GetScheduleAsync(CancellationToken cancellationToken = default)
        => IncludeSchedule().AsNoTracking().OrderBy(x => x.TimeSlot!.DayOfWeek).ThenBy(x => x.TimeSlot!.LessonNumber).ToListAsync(cancellationToken);

    public Task<List<ScheduleEntry>> GetScheduleByTeacherAsync(int teacherId, CancellationToken cancellationToken = default)
        => IncludeSchedule()
            .Where(x => x.Lesson!.TeacherId == teacherId)
            .AsNoTracking()
            .OrderBy(x => x.TimeSlot!.DayOfWeek)
            .ThenBy(x => x.TimeSlot!.LessonNumber)
            .ToListAsync(cancellationToken);

    public Task<List<ScheduleEntry>> GetScheduleByGroupAsync(int groupId, CancellationToken cancellationToken = default)
        => IncludeSchedule()
            .Where(x => x.Lesson!.GroupId == groupId)
            .AsNoTracking()
            .OrderBy(x => x.TimeSlot!.DayOfWeek)
            .ThenBy(x => x.TimeSlot!.LessonNumber)
            .ToListAsync(cancellationToken);

    public Task<ScheduleEntry?> GetScheduleEntryByIdAsync(int id, CancellationToken cancellationToken = default)
        => IncludeSchedule().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<List<ScheduleEntry>> GetScheduleForConflictChecksAsync(CancellationToken cancellationToken = default)
        => _dbContext.ScheduleEntries
            .Include(x => x.Lesson)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task ReplaceScheduleAsync(IEnumerable<ScheduleEntry> entries, CancellationToken cancellationToken = default)
    {
        var oldEntries = await _dbContext.ScheduleEntries.ToListAsync(cancellationToken);
        _dbContext.ScheduleEntries.RemoveRange(oldEntries);
        await _dbContext.ScheduleEntries.AddRangeAsync(entries, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateScheduleEntryAsync(ScheduleEntry entry, CancellationToken cancellationToken = default)
    {
        _dbContext.ScheduleEntries.Update(entry);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<ScheduleEntry> IncludeSchedule()
        => _dbContext.ScheduleEntries
            .Include(x => x.TimeSlot)
            .Include(x => x.Room)
            .Include(x => x.Lesson).ThenInclude(x => x!.Subject)
            .Include(x => x.Lesson).ThenInclude(x => x!.Teacher)
            .Include(x => x.Lesson).ThenInclude(x => x!.Group);
}
