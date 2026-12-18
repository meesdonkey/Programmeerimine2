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
            if (request.IsExact == true && request.IsMiss == true)
            {
                return new OperationResult<PagedResult<PredictionDto>>(PagedResult<PredictionDto>.Empty());
            }

            if (request.MinPoints != null && request.MaxPoints != null && request.MinPoints > request.MaxPoints)
            {
                return new OperationResult<PagedResult<PredictionDto>>(PagedResult<PredictionDto>.Empty());
            }

            if (request.IsExact == true && request.MaxPoints < 5)
            {
                return new OperationResult<PagedResult<PredictionDto>>(PagedResult<PredictionDto>.Empty());
            }

            if (request.IsMiss == true && request.MinPoints > 0)
            {
                return new OperationResult<PagedResult<PredictionDto>>(PagedResult<PredictionDto>.Empty());
            }

            var query = _context.Predictions.AsNoTracking();

            if (request.UserId != null)
            {
                query = query.Where(item => item.UserId == request.UserId);
            }

            if (request.MatchId != null)
            {
                query = query.Where(item => item.MatchId == request.MatchId);
            }

            if (request.MinPoints != null)
            {
                query = query.Where(item => item.Points >= request.MinPoints);
            }

            if (request.MaxPoints != null)
            {
                query = query.Where(item => item.Points <= request.MaxPoints);
            }

            if (request.IsExact == true)
            {
                query = query.Where(item => item.Points == 5);
            }
            else if (request.IsExact == false)
            {
                query = query.Where(item => item.Points != 5);
            }

            if (request.IsMiss == true)
            {
                query = query.Where(item => item.Points == 0);
            }
            else if (request.IsMiss == false)
            {
                query = query.Where(item => item.Points != 0);
            }

            var result = await query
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

        internal static PredictionDto ToDto(Prediction item)
        {
            return new PredictionDto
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
            };
        }
    }
}
