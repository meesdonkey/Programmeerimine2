using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IBaseRepository<T> where T : class
    {
        Task<T> Get(int id, CancellationToken cancellationToken = default);
        Task<IList<T>> List(CancellationToken cancellationToken = default);
        Task<IList<T>> List(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
