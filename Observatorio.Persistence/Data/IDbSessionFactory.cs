using System.Data;

namespace Observatorio.Persistence.Data;

public interface IDbSessionFactory
{
    Task<T> ExecuteAsync<T>(Func<IDbConnection, IDbTransaction, Task<T>> action, int? currentUserId = null);
    Task ExecuteAsync(Func<IDbConnection, IDbTransaction, Task> action, int? currentUserId = null);
}
