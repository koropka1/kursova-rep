namespace AutoSchedule.Api.Domain.Entities;

public class StudentGroup
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
