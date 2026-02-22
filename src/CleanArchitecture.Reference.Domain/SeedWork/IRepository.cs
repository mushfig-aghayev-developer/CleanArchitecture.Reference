namespace CleanArchitecture.Domain.SeedWork
{
    public interface IRepository : IUnitOfWork
    {
    }

    public interface IRepository<T> : IRepository where T : class, IAggregateRoot
    {
    }
}
