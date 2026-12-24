using Thezio.Domain.Enums;

namespace Thezio.Domain.Entities;

public class TopicApplication
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int TopicId { get; set; }
    public Topic Topic { get; set; } = null!;
    
    public int PreferenceRank { get; set; }
    public string Motivation { get; set; } = string.Empty;
    
    public int? ProfessorScore { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
