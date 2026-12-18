using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IScoreboardRepository : IBaseRepository<Scoreboard>
    {
    }

    public class ScoreboardRepository : BaseRepository<Scoreboard>, IScoreboardRepository
    {
        public ScoreboardRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override Task<Scoreboard> Get(int id, CancellationToken cancellationToken = default)
        {
            return WithNames().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        }

        public override async Task<IList<Scoreboard>> List(CancellationToken cancellationToken = default)
        {
            return await WithNames().ToListAsync(cancellationToken);
        }

        public override async Task<IList<Scoreboard>> List(Expression<Func<Scoreboard, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await WithNames().Where(predicate).ToListAsync(cancellationToken);
        }

        private IQueryable<Scoreboard> WithNames()
        {
            return DbSet
                .Include(item => item.User)
                .Include(item => item.Tournament);
        }
    }
}
