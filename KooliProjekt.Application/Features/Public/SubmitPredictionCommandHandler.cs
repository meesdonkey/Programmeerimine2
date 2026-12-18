using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Security;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class SubmitPredictionCommandHandler : IRequestHandler<SubmitPredictionCommand, OperationResult<int>>
    {
        private readonly IPredictionRepository _predictions;
        private readonly IMatchRepository _matches;
        private readonly IScoreboardRepository _scoreboards;
        private readonly IUserProvider _currentUser;
        private readonly IUnitOfWork _unitOfWork;

        public SubmitPredictionCommandHandler(
            IPredictionRepository predictions,
            IMatchRepository matches,
            IScoreboardRepository scoreboards,
            IUserProvider currentUser,
            IUnitOfWork unitOfWork)
        {
            _predictions = predictions;
            _matches = matches;
            _scoreboards = scoreboards;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SubmitPredictionCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.GetUserId();
            var existing = await _predictions.List(
                item => item.UserId == userId && item.MatchId == request.MatchId,
                cancellationToken);
            if (existing.Any())
            {
                return new OperationResult<int>().AddError("Sul on sellele mängule juba ennustus. Muuda seda, ära lisa uut.");
            }

            var match = await _matches.Get(request.MatchId, cancellationToken);
            var prediction = new Prediction
            {
                UserId = userId,
                MatchId = match.Id,
                Team1Score = request.Team1Score,
                Team2Score = request.Team2Score,
                Points = PredictionScore.Calculate(request.Team1Score, request.Team2Score, match.Team1Score, match.Team2Score)
            };
            _predictions.Add(prediction);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await PredictionScore.UpdateTournamentScore(_predictions, _scoreboards, userId, match.TournamentId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new OperationResult<int>(prediction.Id);
        }
    }
}
