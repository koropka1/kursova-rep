using AutoSchedule.Api.Application.Common;
using AutoSchedule.Api.Application.DTOs;
using AutoSchedule.Api.Domain.Entities;
using AutoSchedule.Api.Infrastructure.Repositories;

namespace AutoSchedule.Api.Application.Services;

public interface ITeacherService
{
    Task<List<TeacherDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TeacherDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TeacherDto> CreateAsync(TeacherDto dto, CancellationToken cancellationToken = default);
    Task<TeacherDto> UpdateAsync(int id, TeacherDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IStudentGroupService
{
    Task<List<StudentGroupDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<StudentGroupDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<StudentGroupDto> CreateAsync(StudentGroupDto dto, CancellationToken cancellationToken = default);
    Task<StudentGroupDto> UpdateAsync(int id, StudentGroupDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface ISubjectService
{
    Task<List<SubjectDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<SubjectDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<SubjectDto> CreateAsync(SubjectDto dto, CancellationToken cancellationToken = default);
    Task<SubjectDto> UpdateAsync(int id, SubjectDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IRoomService
{
    Task<List<RoomDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<RoomDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<RoomDto> CreateAsync(RoomDto dto, CancellationToken cancellationToken = default);
    Task<RoomDto> UpdateAsync(int id, RoomDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface ILessonService
{
    Task<List<LessonDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<LessonDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<LessonDto> CreateAsync(LessonDto dto, CancellationToken cancellationToken = default);
    Task<LessonDto> UpdateAsync(int id, LessonDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public class TeacherService(IRepository<Teacher> repository) : ITeacherService
{
    public async Task<List<TeacherDto>> GetAllAsync(CancellationToken cancellationToken = default)
        => (await repository.GetAllAsync(cancellationToken)).Select(Map).ToList();
    public async Task<TeacherDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Map(await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(Teacher), id));
    public async Task<TeacherDto> CreateAsync(TeacherDto dto, CancellationToken cancellationToken = default)
        => Map(await repository.AddAsync(new Teacher { Name = dto.Name.Trim() }, cancellationToken));
    public async Task<TeacherDto> UpdateAsync(int id, TeacherDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(Teacher), id);
        entity.Name = dto.Name.Trim();
        await repository.UpdateAsync(entity, cancellationToken);
        return Map(entity);
    }
    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        => await repository.DeleteAsync(await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(Teacher), id), cancellationToken);
    private static TeacherDto Map(Teacher t) => new() { Id = t.Id, Name = t.Name };
}

public class StudentGroupService(IRepository<StudentGroup> repository) : IStudentGroupService
{
    public async Task<List<StudentGroupDto>> GetAllAsync(CancellationToken cancellationToken = default)
        => (await repository.GetAllAsync(cancellationToken)).Select(x => new StudentGroupDto { Id = x.Id, Name = x.Name }).ToList();
    public async Task<StudentGroupDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var e = await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(StudentGroup), id);
        return new StudentGroupDto { Id = e.Id, Name = e.Name };
    }
    public async Task<StudentGroupDto> CreateAsync(StudentGroupDto dto, CancellationToken cancellationToken = default)
    {
        var e = await repository.AddAsync(new StudentGroup { Name = dto.Name.Trim() }, cancellationToken);
        return new StudentGroupDto { Id = e.Id, Name = e.Name };
    }
    public async Task<StudentGroupDto> UpdateAsync(int id, StudentGroupDto dto, CancellationToken cancellationToken = default)
    {
        var e = await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(StudentGroup), id);
        e.Name = dto.Name.Trim();
        await repository.UpdateAsync(e, cancellationToken);
        return new StudentGroupDto { Id = e.Id, Name = e.Name };
    }
    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        => await repository.DeleteAsync(await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(StudentGroup), id), cancellationToken);
}

public class SubjectService(IRepository<Subject> repository) : ISubjectService
{
    public async Task<List<SubjectDto>> GetAllAsync(CancellationToken cancellationToken = default)
        => (await repository.GetAllAsync(cancellationToken)).Select(x => new SubjectDto { Id = x.Id, Name = x.Name }).ToList();
    public async Task<SubjectDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var e = await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(Subject), id);
        return new SubjectDto { Id = e.Id, Name = e.Name };
    }
    public async Task<SubjectDto> CreateAsync(SubjectDto dto, CancellationToken cancellationToken = default)
    {
        var e = await repository.AddAsync(new Subject { Name = dto.Name.Trim() }, cancellationToken);
        return new SubjectDto { Id = e.Id, Name = e.Name };
    }
    public async Task<SubjectDto> UpdateAsync(int id, SubjectDto dto, CancellationToken cancellationToken = default)
    {
        var e = await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(Subject), id);
        e.Name = dto.Name.Trim();
        await repository.UpdateAsync(e, cancellationToken);
        return new SubjectDto { Id = e.Id, Name = e.Name };
    }
    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        => await repository.DeleteAsync(await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(Subject), id), cancellationToken);
}

public class RoomService(IRepository<Room> repository) : IRoomService
{
    public async Task<List<RoomDto>> GetAllAsync(CancellationToken cancellationToken = default)
        => (await repository.GetAllAsync(cancellationToken)).Select(x => new RoomDto { Id = x.Id, Capacity = x.Capacity }).ToList();
    public async Task<RoomDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var e = await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(Room), id);
        return new RoomDto { Id = e.Id, Capacity = e.Capacity };
    }
    public async Task<RoomDto> CreateAsync(RoomDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.Capacity <= 0) throw new AppException("Room capacity must be greater than 0.");
        var e = await repository.AddAsync(new Room { Capacity = dto.Capacity }, cancellationToken);
        return new RoomDto { Id = e.Id, Capacity = e.Capacity };
    }
    public async Task<RoomDto> UpdateAsync(int id, RoomDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.Capacity <= 0) throw new AppException("Room capacity must be greater than 0.");
        var e = await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(Room), id);
        e.Capacity = dto.Capacity;
        await repository.UpdateAsync(e, cancellationToken);
        return new RoomDto { Id = e.Id, Capacity = e.Capacity };
    }
    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        => await repository.DeleteAsync(await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(Room), id), cancellationToken);
}

public class LessonService(IRepository<Lesson> repository) : ILessonService
{
    public async Task<List<LessonDto>> GetAllAsync(CancellationToken cancellationToken = default)
        => (await repository.GetAllAsync(cancellationToken)).Select(Map).ToList();
    public async Task<LessonDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Map(await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(Lesson), id));
    public async Task<LessonDto> CreateAsync(LessonDto dto, CancellationToken cancellationToken = default)
    {
        Validate(dto);
        var e = await repository.AddAsync(Map(dto), cancellationToken);
        return Map(e);
    }
    public async Task<LessonDto> UpdateAsync(int id, LessonDto dto, CancellationToken cancellationToken = default)
    {
        Validate(dto);
        var e = await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(Lesson), id);
        e.SubjectId = dto.SubjectId;
        e.TeacherId = dto.TeacherId;
        e.GroupId = dto.GroupId;
        e.HoursPerWeek = dto.HoursPerWeek;
        await repository.UpdateAsync(e, cancellationToken);
        return Map(e);
    }
    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        => await repository.DeleteAsync(await CrudHelpers.Require(repository.GetByIdAsync(id, cancellationToken), nameof(Lesson), id), cancellationToken);
    private static void Validate(LessonDto dto)
    {
        if (dto.HoursPerWeek <= 0) throw new AppException("HoursPerWeek must be greater than 0.");
    }
    private static Lesson Map(LessonDto d) => new() { SubjectId = d.SubjectId, TeacherId = d.TeacherId, GroupId = d.GroupId, HoursPerWeek = d.HoursPerWeek };
    private static LessonDto Map(Lesson e) => new() { Id = e.Id, SubjectId = e.SubjectId, TeacherId = e.TeacherId, GroupId = e.GroupId, HoursPerWeek = e.HoursPerWeek };
}

internal static class CrudHelpers
{
    public static async Task<T> Require<T>(Task<T?> task, string entityName, int id) where T : class
        => await task ?? throw new AppException($"{entityName} with id {id} was not found.", 404);
}
