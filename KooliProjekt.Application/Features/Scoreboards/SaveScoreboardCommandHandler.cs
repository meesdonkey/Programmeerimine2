using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class SaveScoreboardCommandHandler : IRequestHandler<SaveScoreboardCommand, OperationResult<int>>
    {
        private readonly IScoreboardRepository _scoreboards;
        private readonly IUnitOfWork _unitOfWork;

        public SaveScoreboardCommandHandler(IScoreboardRepository scoreboards, IUnitOfWork unitOfWork)
        {
            _scoreboards = scoreboards;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveScoreboardCommand request, CancellationToken cancellationToken)
        {
            Scoreboard scoreboard;

            if (request.Id == null || request.Id <= 0)
            {
                scoreboard = new Scoreboard();
                _scoreboards.Add(scoreboard);
            }
            else
            {
                scoreboard = await _scoreboards.Get(request.Id.Value, cancellationToken);
                if (scoreboard == null)
                {
                    return new OperationResult<int>().AddError("Punktirida ei leitud.");
                }
            }

            scoreboard.TournamentId = request.TournamentId;
            scoreboard.UserId = request.UserId;
            scoreboard.Score = request.Score;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult<int>(scoreboard.Id);
        }
    }
}
