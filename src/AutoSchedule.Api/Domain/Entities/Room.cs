namespace AutoSchedule.Api.Domain.Entities;

public class Room
{
    public int Id { get; set; }
    public int Capacity { get; set; }

    public ICollection<ScheduleEntry> ScheduleEntries { get; set; } = new List<ScheduleEntry>();
}
