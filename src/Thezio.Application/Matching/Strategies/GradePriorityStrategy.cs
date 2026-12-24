namespace Thezio.Application.Matching.Strategies;

public class GradePriorityStrategy : MatchingStrategyBase
{
    public override string Key => "gpa";
    public override string DisplayName => "Grade priority";
    public override string Description =>
        "Students choose in descending order of GPA. Each gets their best-ranked topic that still has a free slot.";

    protected override IReadOnlyList<MatchedPair> Allocate(
        IReadOnlyDictionary<int, int> capacityByTopic,
        IReadOnlyDictionary<int, MatchingStudent> students,
        IReadOnlyList<MatchingPreference> preferences)
    {
        var order = students.Values
            .OrderByDescending(s => s.Gpa)
            .ThenBy(s => s.StudentId)
            .Select(s => s.StudentId);

        return SerialPick(order, capacityByTopic, preferences);
    }
}
