using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IMatchRepository : IBaseRepository<Match>
    {
    }

    public class MatchRepository : BaseRepository<Match>, IMatchRepository
    {
        public MatchRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override Task<Match> Get(int id, CancellationToken cancellationToken = default)
        {
            return WithTeams().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        }

        public override async Task<IList<Match>> List(CancellationToken cancellationToken = default)
        {
            return await WithTeams().ToListAsync(cancellationToken);
        }

        public override async Task<IList<Match>> List(Expression<Func<Match, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await WithTeams().Where(predicate).ToListAsync(cancellationToken);
        }

        private IQueryable<Match> WithTeams()
        {
            return DbSet
                .Include(item => item.Tournament)
                .Include(item => item.Team1)
                .Include(item => item.Team2);
        }
    }
}
