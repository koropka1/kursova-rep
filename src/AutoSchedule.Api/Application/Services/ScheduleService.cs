using AutoSchedule.Api.Application.Common;
using AutoSchedule.Api.Application.DTOs;
using AutoSchedule.Api.Domain.Entities;
using AutoSchedule.Api.Infrastructure.Repositories;

namespace AutoSchedule.Api.Application.Services;

public interface IScheduleService
{
    Task<GenerateScheduleResponseDto> GenerateAsync(CancellationToken cancellationToken = default);
    Task<List<ScheduleEntryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<ScheduleEntryDto>> GetByTeacherAsync(int teacherId, CancellationToken cancellationToken = default);
    Task<List<ScheduleEntryDto>> GetByGroupAsync(int groupId, CancellationToken cancellationToken = default);
    Task<ScheduleEntryDto> UpdateEntryAsync(int scheduleEntryId, int timeSlotId, int roomId, CancellationToken cancellationToken = default);
}

public class ScheduleService : IScheduleService
{
    private readonly IScheduleRepository _scheduleRepository;

    public ScheduleService(IScheduleRepository scheduleRepository)
    {
        _scheduleRepository = scheduleRepository;
    }

    public async Task<GenerateScheduleResponseDto> GenerateAsync(CancellationToken cancellationToken = default)
    {
        var lessons = await _scheduleRepository.GetLessonsWithRelationsAsync(cancellationToken);
        var rooms = await _scheduleRepository.GetRoomsAsync(cancellationToken);
        var timeSlots = await _scheduleRepository.GetTimeSlotsAsync(cancellationToken);

        if (lessons.Count == 0) throw new AppException("No lessons found. Add lessons before generating schedule.");
        if (rooms.Count == 0) throw new AppException("No rooms found. Add rooms before generating schedule.");
        if (timeSlots.Count == 0) throw new AppException("No time slots found. Seed or create time slots first.");

        var sessions = lessons
            .SelectMany(lesson => Enumerable.Range(1, lesson.HoursPerWeek).Select(_ => lesson))
            .OrderByDescending(x => x.HoursPerWeek)
            .ThenBy(x => x.Id)
            .ToList();

        var teacherBusy = new HashSet<(int TeacherId, int TimeSlotId)>();
        var groupBusy = new HashSet<(int GroupId, int TimeSlotId)>();
        var roomBusy = new HashSet<(int RoomId, int TimeSlotId)>();
        var result = new List<ScheduleEntry>();
        var unassigned = new List<int>();

        foreach (var lesson in sessions)
        {
            var assigned = false;
            foreach (var slot in timeSlots)
            {
                if (teacherBusy.Contains((lesson.TeacherId, slot.Id)) || groupBusy.Contains((lesson.GroupId, slot.Id)))
                {
                    continue;
                }

                foreach (var room in rooms)
                {
                    if (roomBusy.Contains((room.Id, slot.Id)))
                    {
                        continue;
                    }

                    result.Add(new ScheduleEntry
                    {
                        LessonId = lesson.Id,
                        TimeSlotId = slot.Id,
                        RoomId = room.Id
                    });

                    teacherBusy.Add((lesson.TeacherId, slot.Id));
                    groupBusy.Add((lesson.GroupId, slot.Id));
                    roomBusy.Add((room.Id, slot.Id));
                    assigned = true;
                    break;
                }

                if (assigned) break;
            }

            if (!assigned) unassigned.Add(lesson.Id);
        }

        if (unassigned.Count > 0)
        {
            throw new AppException($"Unable to assign all lessons. Unassigned lesson IDs: {string.Join(", ", unassigned)}");
        }

        await _scheduleRepository.ReplaceScheduleAsync(result, cancellationToken);
        var schedule = await _scheduleRepository.GetScheduleAsync(cancellationToken);
        return new GenerateScheduleResponseDto
        {
            Success = true,
            Message = "Schedule generated successfully.",
            Entries = schedule.Select(Map).ToList()
        };
    }

    public async Task<List<ScheduleEntryDto>> GetAllAsync(CancellationToken cancellationToken = default)
        => (await _scheduleRepository.GetScheduleAsync(cancellationToken)).Select(Map).ToList();

    public async Task<List<ScheduleEntryDto>> GetByTeacherAsync(int teacherId, CancellationToken cancellationToken = default)
        => (await _scheduleRepository.GetScheduleByTeacherAsync(teacherId, cancellationToken)).Select(Map).ToList();

    public async Task<List<ScheduleEntryDto>> GetByGroupAsync(int groupId, CancellationToken cancellationToken = default)
        => (await _scheduleRepository.GetScheduleByGroupAsync(groupId, cancellationToken)).Select(Map).ToList();

    public async Task<ScheduleEntryDto> UpdateEntryAsync(int scheduleEntryId, int timeSlotId, int roomId, CancellationToken cancellationToken = default)
    {
        var entry = await _scheduleRepository.GetScheduleEntryByIdAsync(scheduleEntryId, cancellationToken)
            ?? throw new AppException($"Schedule entry {scheduleEntryId} not found.", 404);

        var allEntries = await _scheduleRepository.GetScheduleForConflictChecksAsync(cancellationToken);

        var teacherId = entry.Lesson!.TeacherId;
        var groupId = entry.Lesson.GroupId;

        var teacherConflict = allEntries.Any(x => x.Id != scheduleEntryId && x.TimeSlotId == timeSlotId && x.Lesson!.TeacherId == teacherId);
        if (teacherConflict)
        {
            throw new AppException("Cannot update: teacher already has a lesson in this time slot.");
        }

        var groupConflict = allEntries.Any(x => x.Id != scheduleEntryId && x.TimeSlotId == timeSlotId && x.Lesson!.GroupId == groupId);
        if (groupConflict)
        {
            throw new AppException("Cannot update: group already has a lesson in this time slot.");
        }

        var roomConflict = allEntries.Any(x => x.Id != scheduleEntryId && x.TimeSlotId == timeSlotId && x.RoomId == roomId);
        if (roomConflict)
        {
            throw new AppException("Cannot update: room is already occupied in this time slot.");
        }

        entry.TimeSlotId = timeSlotId;
        entry.RoomId = roomId;
        await _scheduleRepository.UpdateScheduleEntryAsync(entry, cancellationToken);

        var updated = await _scheduleRepository.GetScheduleEntryByIdAsync(scheduleEntryId, cancellationToken)
            ?? throw new AppException($"Schedule entry {scheduleEntryId} not found after update.", 404);
        return Map(updated);
    }

    private static ScheduleEntryDto Map(ScheduleEntry x)
        => new()
        {
            Id = x.Id,
            LessonId = x.LessonId,
            SubjectId = x.Lesson!.SubjectId,
            SubjectName = x.Lesson.Subject!.Name,
            TeacherId = x.Lesson.TeacherId,
            TeacherName = x.Lesson.Teacher!.Name,
            GroupId = x.Lesson.GroupId,
            GroupName = x.Lesson.Group!.Name,
            RoomId = x.RoomId,
            RoomCapacity = x.Room!.Capacity,
            DayOfWeek = x.TimeSlot!.DayOfWeek,
            LessonNumber = x.TimeSlot.LessonNumber
        };
}
