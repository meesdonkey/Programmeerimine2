using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class GetScoreboardQuery : IRequest<OperationResult<ScoreboardDto>>
    {
        public int Id { get; set; }
    }
}
