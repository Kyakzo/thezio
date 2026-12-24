namespace Thezio.Application.Matching;

public interface IMatchingStrategyProvider
{
    IReadOnlyList<IMatchingStrategy> GetAll();
    IMatchingStrategy? Find(string key);
}
