namespace Thezio.Application.Matching.Strategies;

/// Students follow their ranking, professors' preferences come from the score they gave each applicant (then GPA as a tie-breaker). The result is stable: no student and topic [...]
/// [...] would both rather be matched to each other than to what they got.
public class StableMatchingStrategy : MatchingStrategyBase
{
    public override string Key => "stable";
    public override string DisplayName => "Stable matching (Gale-Shapley)";
    public override string Description =>
        "Balances both sides: students follow their ranking, professors prefer applicants they scored higher (GPA breaks ties). No pair would both rather swap.";

    protected override IReadOnlyList<MatchedPair> Allocate(
        IReadOnlyDictionary<int, int> capacityByTopic,
        IReadOnlyDictionary<int, MatchingStudent> students,
        IReadOnlyList<MatchingPreference> preferences)
    {
        var wishes = preferences.GroupBy(p => p.StudentId)
            .ToDictionary(g => g.Key, g => g.OrderBy(p => p.Rank).ToList());
        var nextProposal = wishes.Keys.ToDictionary(id => id, _ => 0);
        var held = capacityByTopic.Keys.ToDictionary(id => id, _ => new List<MatchingPreference>());

        var free = new Queue<int>(wishes.Keys.OrderBy(id => id));

        while (free.Count > 0)
        {
            var studentId = free.Dequeue();
            var list = wishes[studentId];
            if (nextProposal[studentId] >= list.Count) continue; // ran out of options

            var proposal = list[nextProposal[studentId]++];
            var holders = held[proposal.TopicId];
            holders.Add(proposal);

            if (holders.Count > capacityByTopic[proposal.TopicId])
            {
                var rejected = holders
                    .OrderBy(p => p.ProfessorScore ?? -1)
                    .ThenBy(p => students[p.StudentId].Gpa)
                    .ThenByDescending(p => p.StudentId)
                    .First();
                holders.Remove(rejected);
                free.Enqueue(rejected.StudentId);
            }
        }

        return held
            .SelectMany(kv => kv.Value.Select(p => new MatchedPair(p.StudentId, kv.Key)))
            .OrderBy(p => p.StudentId)
            .ToList();
    }
}
