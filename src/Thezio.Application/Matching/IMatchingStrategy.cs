namespace Thezio.Application.Matching;

/// A way of assigning students to topics.

public interface IMatchingStrategy
{
    string Key { get; }
    string DisplayName { get; }
    string Description { get; }

    MatchingResult Match(MatchingInput input);
}
