namespace Thezio.Domain.Entities;

public class Assignment
{
    public int Id { get; set; }
    public int AllocationRoundId { get; set; }
    public AllocationRound AllocationRound { get; set; } = null!;
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int TopicId { get; set; }
    public Topic Topic { get; set; } = null!;
}
