namespace AutoSchedule.Api.Domain.Entities;

public class ScheduleEntry
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public int TimeSlotId { get; set; }
    public int RoomId { get; set; }

    public Lesson? Lesson { get; set; }
    public TimeSlot? TimeSlot { get; set; }
    public Room? Room { get; set; }
}
