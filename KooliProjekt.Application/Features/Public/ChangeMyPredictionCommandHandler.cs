using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Security;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeMyPredictionCommandHandler : IRequestHandler<ChangeMyPredictionCommand, OperationResult<int>>
    {
        private readonly IPredictionRepository _predictions;
        private readonly IScoreboardRepository _scoreboards;
        private readonly IUserProvider _currentUser;
        private readonly IUnitOfWork _unitOfWork;

        public ChangeMyPredictionCommandHandler(
            IPredictionRepository predictions,
            IScoreboardRepository scoreboards,
            IUserProvider currentUser,
            IUnitOfWork unitOfWork)
        {
            _predictions = predictions;
            _scoreboards = scoreboards;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(ChangeMyPredictionCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.GetUserId();
            var owned = await _predictions.List(
                item => item.Id == request.PredictionId && item.UserId == userId,
                cancellationToken);
            var prediction = owned.FirstOrDefault();
            if (prediction == null)
            {
                return new OperationResult<int>().AddError("Ennustust ei leitud.");
            }

            prediction.Team1Score = request.Team1Score;
            prediction.Team2Score = request.Team2Score;
            prediction.Points = PredictionScore.Calculate(
                request.Team1Score,
                request.Team2Score,
                prediction.Match.Team1Score,
                prediction.Match.Team2Score);
            await PredictionScore.UpdateTournamentScore(
                _predictions,
                _scoreboards,
                userId,
                prediction.Match.TournamentId,
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult<int>(prediction.Id);
        }
    }
}
