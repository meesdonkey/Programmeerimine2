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
            var result = await _context.Tournaments
                .AsNoTracking()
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
