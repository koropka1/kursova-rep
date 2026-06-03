namespace AutoSchedule.Api.Application.DTOs;

public class ScheduleEntryDto
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public int TeacherId { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int RoomId { get; set; }
    public int RoomCapacity { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public int LessonNumber { get; set; }
}

public class GenerateScheduleResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public ICollection<ScheduleEntryDto> Entries { get; set; } = new List<ScheduleEntryDto>();
}
