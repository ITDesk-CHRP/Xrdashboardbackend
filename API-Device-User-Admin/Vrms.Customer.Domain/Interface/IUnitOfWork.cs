namespace Vrms.Customer.Domain.Interface;

public interface IUnitOfWork
{
    void Commit();
    Task CommitAsync();
}