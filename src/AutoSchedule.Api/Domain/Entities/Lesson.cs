namespace AutoSchedule.Api.Domain.Entities;

public class Lesson
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public int TeacherId { get; set; }
    public int GroupId { get; set; }
    public int HoursPerWeek { get; set; }

    public Subject? Subject { get; set; }
    public Teacher? Teacher { get; set; }
    public StudentGroup? Group { get; set; }
    public ICollection<ScheduleEntry> ScheduleEntries { get; set; } = new List<ScheduleEntry>();
}
