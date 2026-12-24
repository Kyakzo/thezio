using Thezio.Domain.Enums;

namespace Thezio.Domain.Entities;

public class Topic
{
    public int Id { get; set; }
    public int ProfessorId { get; set; }
    public Professor Professor { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? RequiredSkills { get; set; }
    public int Slots { get; set; } = 1;
    public TopicStatus Status { get; set; } = TopicStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TopicApplication> Applications { get; set; } = new List<TopicApplication>();
}
