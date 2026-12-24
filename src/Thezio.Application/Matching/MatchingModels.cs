namespace Thezio.Application.Matching;

public record MatchingTopic(int TopicId, int Capacity);

public record MatchingStudent(int StudentId, decimal Gpa);

/// A student's ranked wish for a topic, plus the professor's optional score for that applicant.
public record MatchingPreference(int StudentId, int TopicId, int Rank, int? ProfessorScore, DateTime AppliedAt);

public record MatchingInput(
    IReadOnlyList<MatchingTopic> Topics,
    IReadOnlyList<MatchingStudent> Students,
    IReadOnlyList<MatchingPreference> Preferences);

public record MatchedPair(int StudentId, int TopicId);

public record MatchingResult(IReadOnlyList<MatchedPair> Pairs);
