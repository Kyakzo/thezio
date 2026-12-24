namespace Thezio.Domain.Entities;

public class Student
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public string StudentNumber { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public decimal Gpa { get; set; }

    public ICollection<TopicApplication> Applications { get; set; } = new List<TopicApplication>();
}
