using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class SaveTournamentCommandHandler : IRequestHandler<SaveTournamentCommand, OperationResult<int>>
    {
        private readonly ITournamentRepository _tournaments;
        private readonly IUnitOfWork _unitOfWork;

        public SaveTournamentCommandHandler(ITournamentRepository tournaments, IUnitOfWork unitOfWork)
        {
            _tournaments = tournaments;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveTournamentCommand request, CancellationToken cancellationToken)
        {
            Tournament tournament;

            if (request.Id == null || request.Id <= 0)
            {
                tournament = new Tournament();
                _tournaments.Add(tournament);
            }
            else
            {
                tournament = await _tournaments.Get(request.Id.Value, cancellationToken);
                if (tournament == null)
                {
                    return new OperationResult<int>().AddError("Turniiri ei leitud.");
                }
            }

            tournament.Name = request.Name;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult<int>(tournament.Id);
        }
    }
}
