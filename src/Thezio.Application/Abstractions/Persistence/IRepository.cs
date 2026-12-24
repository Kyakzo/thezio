namespace Thezio.Application.Abstractions.Persistence;

public interface IRepository<T> : IReadRepository<T>, IWriteRepository<T> where T : class
{
}
