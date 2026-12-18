using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Teams
{
    public class ListTeamsQueryHandler : IRequestHandler<ListTeamsQuery, OperationResult<PagedResult<TeamDto>>>
    {
        private readonly ApplicationDbContext _context;

        public ListTeamsQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<PagedResult<TeamDto>>> Handle(ListTeamsQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Teams.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                query = query.Where(item => item.Name.Contains(request.Name));
            }

            if (request.TournamentId != null)
            {
                var tournamentId = request.TournamentId.Value;
                query = query.Where(team => _context.Matches.Any(match =>
                    match.TournamentId == tournamentId &&
                    (match.Team1Id == team.Id || match.Team2Id == team.Id)));
            }

            var result = await query
                .OrderBy(item => item.Name)
                .Select(item => new TeamDto
                {
                    Id = item.Id,
                    Name = item.Name
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return new OperationResult<PagedResult<TeamDto>>(result);
        }
    }
}
