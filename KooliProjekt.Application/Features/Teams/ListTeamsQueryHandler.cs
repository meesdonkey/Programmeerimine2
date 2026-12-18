using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class ListTeamsQueryHandler : IRequestHandler<ListTeamsQuery, OperationResult<PagedResult<TeamDto>>>
    {
        private readonly ITeamRepository _teams;

        public ListTeamsQueryHandler(ITeamRepository teams)
        {
            _teams = teams;
        }

        public async Task<OperationResult<PagedResult<TeamDto>>> Handle(ListTeamsQuery request, CancellationToken cancellationToken)
        {
            var teams = await _teams.List(cancellationToken);
            var dtos = teams
                .OrderBy(item => item.Name)
                .Select(item => new TeamDto
                {
                    Id = item.Id,
                    Name = item.Name
                });

            return new OperationResult<PagedResult<TeamDto>>(dtos.ToPagedResult(request.Page, request.PageSize));
        }
    }
}
