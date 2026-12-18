using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class ListTournamentsQueryHandler : IRequestHandler<ListTournamentsQuery, OperationResult<PagedResult<TournamentDto>>>
    {
        private readonly ITournamentRepository _tournaments;

        public ListTournamentsQueryHandler(ITournamentRepository tournaments)
        {
            _tournaments = tournaments;
        }

        public async Task<OperationResult<PagedResult<TournamentDto>>> Handle(ListTournamentsQuery request, CancellationToken cancellationToken)
        {
            var tournaments = await _tournaments.List(cancellationToken);
            var dtos = tournaments
                .OrderBy(item => item.Id)
                .Select(item => new TournamentDto
                {
                    Id = item.Id,
                    Name = item.Name,
                    MatchCount = item.Matches.Count
                });

            return new OperationResult<PagedResult<TournamentDto>>(dtos.ToPagedResult(request.Page, request.PageSize));
        }
    }
}
