namespace Thezio.Application.Matching.Strategies;

/// Students pick in the order they submitted their earliest application.
public class FirstComeFirstServedStrategy : MatchingStrategyBase
{
    public override string Key => "fcfs";
    public override string DisplayName => "First come, first served";
    public override string Description =>
        "Students choose in the order they first applied. Each gets their best-ranked topic that still has a free slot.";

    protected override IReadOnlyList<MatchedPair> Allocate(
        IReadOnlyDictionary<int, int> capacityByTopic,
        IReadOnlyDictionary<int, MatchingStudent> students,
        IReadOnlyList<MatchingPreference> preferences)
    {
        var order = preferences
            .GroupBy(p => p.StudentId)
            .OrderBy(g => g.Min(p => p.AppliedAt))
            .ThenBy(g => g.Key)
            .Select(g => g.Key);

        return SerialPick(order, capacityByTopic, preferences);
    }
}
