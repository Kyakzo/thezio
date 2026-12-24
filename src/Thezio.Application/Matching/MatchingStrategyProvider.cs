namespace Thezio.Application.Matching;

public class MatchingStrategyProvider : IMatchingStrategyProvider
{
    private readonly IReadOnlyList<IMatchingStrategy> _strategies;

    public MatchingStrategyProvider(IEnumerable<IMatchingStrategy> strategies)
    {
        _strategies = strategies.ToList();
    }

    public IReadOnlyList<IMatchingStrategy> GetAll() => _strategies;

    public IMatchingStrategy? Find(string key) =>
        _strategies.FirstOrDefault(s => string.Equals(s.Key, key, StringComparison.OrdinalIgnoreCase));
}
