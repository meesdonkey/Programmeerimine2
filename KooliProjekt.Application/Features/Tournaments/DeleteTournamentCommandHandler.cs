using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class DeleteTournamentCommandHandler : IRequestHandler<DeleteTournamentCommand, OperationResult>
    {
        private readonly ITournamentRepository _tournaments;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTournamentCommandHandler(ITournamentRepository tournaments, IUnitOfWork unitOfWork)
        {
            _tournaments = tournaments;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(DeleteTournamentCommand request, CancellationToken cancellationToken)
        {
            var tournament = await _tournaments.Get(request.Id, cancellationToken);
            if (tournament == null)
            {
                return new OperationResult().AddError("Turniiri ei leitud.");
            }

            _tournaments.Delete(tournament);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult();
        }
    }
}
