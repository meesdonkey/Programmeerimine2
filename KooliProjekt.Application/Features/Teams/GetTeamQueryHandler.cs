using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class GetTeamQueryHandler : IRequestHandler<GetTeamQuery, OperationResult<TeamDto>>
    {
        private readonly ITeamRepository _teams;

        public GetTeamQueryHandler(ITeamRepository teams)
        {
            _teams = teams;
        }

        public async Task<OperationResult<TeamDto>> Handle(GetTeamQuery request, CancellationToken cancellationToken)
        {
            var team = await _teams.Get(request.Id, cancellationToken);
            if (team == null)
            {
                return new OperationResult<TeamDto>(null);
            }

            return new OperationResult<TeamDto>(new TeamDto
            {
                Id = team.Id,
                Name = team.Name
            });
        }
    }
}
