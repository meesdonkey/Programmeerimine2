using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class SaveTeamCommandHandler : IRequestHandler<SaveTeamCommand, OperationResult<int>>
    {
        private readonly ITeamRepository _teams;
        private readonly IUnitOfWork _unitOfWork;

        public SaveTeamCommandHandler(ITeamRepository teams, IUnitOfWork unitOfWork)
        {
            _teams = teams;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveTeamCommand request, CancellationToken cancellationToken)
        {
            Team team;

            if (request.Id == null || request.Id <= 0)
            {
                team = new Team();
                _teams.Add(team);
            }
            else
            {
                team = await _teams.Get(request.Id.Value, cancellationToken);
                if (team == null)
                {
                    return new OperationResult<int>().AddError("Võistkonda ei leitud.");
                }
            }

            team.Name = request.Name;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult<int>(team.Id);
        }
    }
}
