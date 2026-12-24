using Thezio.Domain.Enums;

namespace Thezio.Domain.Entities;

public class AllocationRound
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    public string StrategyKey { get; set; } = string.Empty;
    public RoundStatus Status { get; set; } = RoundStatus.Draft;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAt { get; set; }

    public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
}
