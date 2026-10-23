using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Predictions
{
    public class ListPredictionsQueryHandler : IRequestHandler<ListPredictionsQuery, OperationResult<PagedResult<PredictionDto>>>
    {
        private readonly ApplicationDbContext _context;

        public ListPredictionsQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<PagedResult<PredictionDto>>> Handle(ListPredictionsQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.Predictions
                .AsNoTracking()
                .OrderByDescending(item => item.Match.Date)
                .ThenBy(item => item.Id)
                .Select(item => new PredictionDto
                {
                    Id = item.Id,
                    UserId = item.UserId,
                    UserName = item.User.UserName,
                    MatchId = item.MatchId,
                    MatchDate = item.Match.Date,
                    Team1Name = item.Match.Team1.Name,
                    Team2Name = item.Match.Team2.Name,
                    PredictedTeam1Score = item.Team1Score,
                    PredictedTeam2Score = item.Team2Score,
                    ActualTeam1Score = item.Match.Team1Score,
                    ActualTeam2Score = item.Match.Team2Score,
                    Points = item.Points
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return new OperationResult<PagedResult<PredictionDto>>(result);
        }
    }
}
