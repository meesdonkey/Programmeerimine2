using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Matches
{
    public class SaveMatchCommandHandler : IRequestHandler<SaveMatchCommand, OperationResult<int>>
    {
        private readonly IMatchRepository _matches;
        private readonly IUnitOfWork _unitOfWork;

        public SaveMatchCommandHandler(IMatchRepository matches, IUnitOfWork unitOfWork)
        {
            _matches = matches;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveMatchCommand request, CancellationToken cancellationToken)
        {
            Match match;

            if (request.Id == null || request.Id <= 0)
            {
                match = new Match();
                _matches.Add(match);
            }
            else
            {
                match = await _matches.Get(request.Id.Value, cancellationToken);
                if (match == null)
                {
                    return new OperationResult<int>().AddError("Mängu ei leitud.");
                }
            }

            match.Date = request.Date;
            match.TournamentId = request.TournamentId;
            match.Team1Id = request.Team1Id;
            match.Team2Id = request.Team2Id;
            match.Team1Score = request.Team1Score;
            match.Team2Score = request.Team2Score;
            match.RoundId = request.RoundId;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult<int>(match.Id);
        }
    }
}
