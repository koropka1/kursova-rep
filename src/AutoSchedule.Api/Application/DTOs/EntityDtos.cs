using System.ComponentModel.DataAnnotations;

namespace AutoSchedule.Api.Application.DTOs;

public class TeacherDto
{
    public int Id { get; set; }
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;
}

public class StudentGroupDto
{
    public int Id { get; set; }
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}

public class SubjectDto
{
    public int Id { get; set; }
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;
}

public class RoomDto
{
    public int Id { get; set; }
    [Range(1, 1000)]
    public int Capacity { get; set; }
}

public class LessonDto
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public int TeacherId { get; set; }
    public int GroupId { get; set; }
    [Range(1, 30)]
    public int HoursPerWeek { get; set; }
}
