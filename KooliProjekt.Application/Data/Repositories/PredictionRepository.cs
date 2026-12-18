using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IPredictionRepository : IBaseRepository<Prediction>
    {
    }

    public class PredictionRepository : BaseRepository<Prediction>, IPredictionRepository
    {
        public PredictionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override Task<Prediction> Get(int id, CancellationToken cancellationToken = default)
        {
            return WithMatch().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        }

        public override async Task<IList<Prediction>> List(CancellationToken cancellationToken = default)
        {
            return await WithMatch().ToListAsync(cancellationToken);
        }

        public override async Task<IList<Prediction>> List(Expression<Func<Prediction, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await WithMatch().Where(predicate).ToListAsync(cancellationToken);
        }

        private IQueryable<Prediction> WithMatch()
        {
            return DbSet
                .Include(item => item.User)
                .Include(item => item.Match).ThenInclude(match => match.Team1)
                .Include(item => item.Match).ThenInclude(match => match.Team2)
                .Include(item => item.Match).ThenInclude(match => match.Tournament);
        }
    }
}
