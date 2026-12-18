using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class ListTournamentsQueryHandler : IRequestHandler<ListTournamentsQuery, OperationResult<PagedResult<TournamentDto>>>
    {
        private readonly ApplicationDbContext _context;

        public ListTournamentsQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<PagedResult<TournamentDto>>> Handle(ListTournamentsQuery request, CancellationToken cancellationToken)
        {
            if (request.IsEmpty == true && request.MinMatchCount > 0)
            {
                return new OperationResult<PagedResult<TournamentDto>>(PagedResult<TournamentDto>.Empty());
            }

            if (request.MinMatchCount != null && request.MaxMatchCount != null && request.MinMatchCount > request.MaxMatchCount)
            {
                return new OperationResult<PagedResult<TournamentDto>>(PagedResult<TournamentDto>.Empty());
            }

            var query = _context.Tournaments.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                query = query.Where(item => item.Name.Contains(request.Name));
            }

            if (request.IsEmpty == true)
            {
                query = query.Where(item => !item.Matches.Any());
            }
            else if (request.IsEmpty == false)
            {
                query = query.Where(item => item.Matches.Any());
            }

            if (request.MinMatchCount != null)
            {
                query = query.Where(item => item.Matches.Count >= request.MinMatchCount);
            }

            if (request.MaxMatchCount != null)
            {
                query = query.Where(item => item.Matches.Count <= request.MaxMatchCount);
            }

            var result = await query
                .OrderBy(item => item.Id)
                .Select(item => new TournamentDto
                {
                    Id = item.Id,
                    Name = item.Name,
                    MatchCount = item.Matches.Count
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return new OperationResult<PagedResult<TournamentDto>>(result);
        }
    }
}
