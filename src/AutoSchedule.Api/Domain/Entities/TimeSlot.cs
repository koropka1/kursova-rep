namespace AutoSchedule.Api.Domain.Entities;

public class TimeSlot
{
    public int Id { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public int LessonNumber { get; set; }

    public ICollection<ScheduleEntry> ScheduleEntries { get; set; } = new List<ScheduleEntry>();
}
