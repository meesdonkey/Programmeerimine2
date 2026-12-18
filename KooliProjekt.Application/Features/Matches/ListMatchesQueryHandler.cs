using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Matches
{
    public class ListMatchesQueryHandler : IRequestHandler<ListMatchesQuery, OperationResult<PagedResult<MatchDto>>>
    {
        private readonly ApplicationDbContext _context;

        public ListMatchesQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<PagedResult<MatchDto>>> Handle(ListMatchesQuery request, CancellationToken cancellationToken)
        {
            if (request.DateFrom != null && request.DateTo != null && request.DateFrom > request.DateTo)
            {
                return new OperationResult<PagedResult<MatchDto>>(PagedResult<MatchDto>.Empty());
            }

            if (request.IsGoalless == true && request.IsDraw == false)
            {
                return new OperationResult<PagedResult<MatchDto>>(PagedResult<MatchDto>.Empty());
            }

            if (request.Team1Id != null && request.Team2Id != null && request.Team1Id == request.Team2Id)
            {
                return new OperationResult<PagedResult<MatchDto>>(PagedResult<MatchDto>.Empty());
            }

            var query = _context.Matches.AsNoTracking();

            if (request.TournamentId != null)
            {
                query = query.Where(item => item.TournamentId == request.TournamentId);
            }

            if (request.TeamId != null)
            {
                query = query.Where(item => item.Team1Id == request.TeamId || item.Team2Id == request.TeamId);
            }

            if (request.Team1Id != null)
            {
                query = query.Where(item => item.Team1Id == request.Team1Id);
            }

            if (request.Team2Id != null)
            {
                query = query.Where(item => item.Team2Id == request.Team2Id);
            }

            if (request.RoundId != null)
            {
                query = query.Where(item => item.RoundId == request.RoundId);
            }

            if (request.DateFrom != null)
            {
                query = query.Where(item => item.Date >= request.DateFrom);
            }

            if (request.DateTo != null)
            {
                query = query.Where(item => item.Date <= request.DateTo);
            }

            if (request.IsDraw == true)
            {
                query = query.Where(item => item.Team1Score == item.Team2Score);
            }
            else if (request.IsDraw == false)
            {
                query = query.Where(item => item.Team1Score != item.Team2Score);
            }

            if (request.IsGoalless == true)
            {
                query = query.Where(item => item.Team1Score == 0 && item.Team2Score == 0);
            }
            else if (request.IsGoalless == false)
            {
                query = query.Where(item => item.Team1Score != 0 || item.Team2Score != 0);
            }

            var result = await query
                .OrderBy(item => item.Date)
                .ThenBy(item => item.Id)
                .Select(item => new MatchDto
                {
                    Id = item.Id,
                    Date = item.Date,
                    RoundId = item.RoundId,
                    TournamentId = item.TournamentId,
                    TournamentName = item.Tournament.Name,
                    Team1Id = item.Team1Id,
                    Team1Name = item.Team1.Name,
                    Team2Id = item.Team2Id,
                    Team2Name = item.Team2.Name,
                    Team1Score = item.Team1Score,
                    Team2Score = item.Team2Score
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return new OperationResult<PagedResult<MatchDto>>(result);
        }

        internal static MatchDto ToDto(Match item)
        {
            return new MatchDto
            {
                Id = item.Id,
                Date = item.Date,
                RoundId = item.RoundId,
                TournamentId = item.TournamentId,
                TournamentName = item.Tournament.Name,
                Team1Id = item.Team1Id,
                Team1Name = item.Team1.Name,
                Team2Id = item.Team2Id,
                Team2Name = item.Team2.Name,
                Team1Score = item.Team1Score,
                Team2Score = item.Team2Score
            };
        }
    }
}
