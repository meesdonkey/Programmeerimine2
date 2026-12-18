using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface ITournamentRepository : IBaseRepository<Tournament>
    {
    }

    public class TournamentRepository : BaseRepository<Tournament>, ITournamentRepository
    {
        public TournamentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override Task<Tournament> Get(int id, CancellationToken cancellationToken = default)
        {
            return WithMatches().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        }

        public override async Task<IList<Tournament>> List(CancellationToken cancellationToken = default)
        {
            return await WithMatches().ToListAsync(cancellationToken);
        }

        public override async Task<IList<Tournament>> List(Expression<Func<Tournament, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await WithMatches().Where(predicate).ToListAsync(cancellationToken);
        }

        private IQueryable<Tournament> WithMatches()
        {
            return DbSet.Include(item => item.Matches);
        }
    }
}
