using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class DeleteTeamCommandHandler : IRequestHandler<DeleteTeamCommand, OperationResult>
    {
        private readonly ITeamRepository _teams;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTeamCommandHandler(ITeamRepository teams, IUnitOfWork unitOfWork)
        {
            _teams = teams;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(DeleteTeamCommand request, CancellationToken cancellationToken)
        {
            var team = await _teams.Get(request.Id, cancellationToken);
            if (team == null)
            {
                return new OperationResult().AddError("Võistkonda ei leitud.");
            }

            _teams.Delete(team);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult();
        }
    }
}
