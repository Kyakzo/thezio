namespace Thezio.Application.Matching;

public abstract class MatchingStrategyBase : IMatchingStrategy
{
    public abstract string Key { get; }
    public abstract string DisplayName { get; }
    public abstract string Description { get; }

    public MatchingResult Match(MatchingInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var knownTopics = input.Topics.Where(t => t.Capacity > 0).ToDictionary(t => t.TopicId, t => t.Capacity);
        var knownStudents = input.Students.ToDictionary(s => s.StudentId);

        // Ignore preferences pointing to unknown/closed topics or unknown students.
        var preferences = input.Preferences
            .Where(p => knownTopics.ContainsKey(p.TopicId) && knownStudents.ContainsKey(p.StudentId))
            .ToList();

        var pairs = Allocate(knownTopics, knownStudents, preferences);
        return new MatchingResult(pairs);
    }

    protected abstract IReadOnlyList<MatchedPair> Allocate(
        IReadOnlyDictionary<int, int> capacityByTopic,
        IReadOnlyDictionary<int, MatchingStudent> students,
        IReadOnlyList<MatchingPreference> preferences);

    /// Gives each student, in the given order, their best-ranked topic that still has a free slot.
    protected static IReadOnlyList<MatchedPair> SerialPick(
        IEnumerable<int> studentOrder,
        IReadOnlyDictionary<int, int> capacityByTopic,
        IReadOnlyList<MatchingPreference> preferences)
    {
        var remaining = capacityByTopic.ToDictionary(kv => kv.Key, kv => kv.Value);
        var byStudent = preferences.GroupBy(p => p.StudentId)
            .ToDictionary(g => g.Key, g => g.OrderBy(p => p.Rank).ToList());
        var result = new List<MatchedPair>();

        foreach (var studentId in studentOrder.Distinct())
        {
            if (!byStudent.TryGetValue(studentId, out var wishes)) continue;

            var pick = wishes.FirstOrDefault(w => remaining[w.TopicId] > 0);
            if (pick is null) continue;

            remaining[pick.TopicId]--;
            result.Add(new MatchedPair(studentId, pick.TopicId));
        }

        return result;
    }
}
