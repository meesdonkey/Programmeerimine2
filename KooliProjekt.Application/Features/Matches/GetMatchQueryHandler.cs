using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Matches
{
    public class GetMatchQueryHandler : IRequestHandler<GetMatchQuery, OperationResult<MatchDto>>
    {
        private readonly IMatchRepository _matches;

        public GetMatchQueryHandler(IMatchRepository matches)
        {
            _matches = matches;
        }

        public async Task<OperationResult<MatchDto>> Handle(GetMatchQuery request, CancellationToken cancellationToken)
        {
            var match = await _matches.Get(request.Id, cancellationToken);
            if (match == null)
            {
                return new OperationResult<MatchDto>(null);
            }

            return new OperationResult<MatchDto>(ListMatchesQueryHandler.ToDto(match));
        }
    }
}
