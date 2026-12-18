using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Predictions
{
    public class ListPredictionsQuery : IRequest<OperationResult<PagedResult<PredictionDto>>>
    {
        public int? UserId { get; set; }
        public int? MatchId { get; set; }
        public int? MinPoints { get; set; }
        public int? MaxPoints { get; set; }
        public bool? IsExact { get; set; }
        public bool? IsMiss { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
