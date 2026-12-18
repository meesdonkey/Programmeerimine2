using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Security;
using KooliProjekt.Application.Features.Predictions;
using KooliProjekt.Application.Features.Scoreboards;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class ListMyPredictionsQuery : IRequest<OperationResult<PagedResult<PredictionDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class ListMyPredictionsQueryValidator : AbstractValidator<ListMyPredictionsQuery>
    {
        public ListMyPredictionsQueryValidator()
        {
            RuleFor(query => query.Page).GreaterThan(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        }
    }

    public class ListMyPredictionsQueryHandler : IRequestHandler<ListMyPredictionsQuery, OperationResult<PagedResult<PredictionDto>>>
    {
        private readonly IPredictionRepository _predictions;
        private readonly IUserProvider _currentUser;

        public ListMyPredictionsQueryHandler(IPredictionRepository predictions, IUserProvider currentUser)
        {
            _predictions = predictions;
            _currentUser = currentUser;
        }

        public async Task<OperationResult<PagedResult<PredictionDto>>> Handle(ListMyPredictionsQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.GetUserId();
            var predictions = await _predictions.List(item => item.UserId == userId, cancellationToken);
            var dtos = predictions
                .OrderByDescending(item => item.Match.Date)
                .ThenBy(item => item.Id)
                .Select(ListPredictionsQueryHandler.ToDto);

            return new OperationResult<PagedResult<PredictionDto>>(dtos.ToPagedResult(request.Page, request.PageSize));
        }
    }

    public class ListMyResultsQuery : IRequest<OperationResult<PagedResult<ScoreboardDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class ListMyResultsQueryValidator : AbstractValidator<ListMyResultsQuery>
    {
        public ListMyResultsQueryValidator()
        {
            RuleFor(query => query.Page).GreaterThan(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        }
    }

    public class ListMyResultsQueryHandler : IRequestHandler<ListMyResultsQuery, OperationResult<PagedResult<ScoreboardDto>>>
    {
        private readonly IScoreboardRepository _scoreboards;
        private readonly IUserProvider _currentUser;

        public ListMyResultsQueryHandler(IScoreboardRepository scoreboards, IUserProvider currentUser)
        {
            _scoreboards = scoreboards;
            _currentUser = currentUser;
        }

        public async Task<OperationResult<PagedResult<ScoreboardDto>>> Handle(ListMyResultsQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.GetUserId();
            var rows = await _scoreboards.List(item => item.UserId == userId, cancellationToken);
            var dtos = rows
                .OrderBy(item => item.Tournament.Name)
                .Select(ListScoreboardsQueryHandler.ToDto);

            return new OperationResult<PagedResult<ScoreboardDto>>(dtos.ToPagedResult(request.Page, request.PageSize));
        }
    }
}
