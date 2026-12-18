using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class ListScoreboardsQuery : IRequest<OperationResult<PagedResult<ScoreboardDto>>>
    {
        public int? TournamentId { get; set; }
        public int? UserId { get; set; }
        public int? MinScore { get; set; }
        public int? MaxScore { get; set; }
        public bool? IsEmpty { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
