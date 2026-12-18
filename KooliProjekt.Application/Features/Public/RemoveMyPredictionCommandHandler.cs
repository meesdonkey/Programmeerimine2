using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Security;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class RemoveMyPredictionCommandHandler : IRequestHandler<RemoveMyPredictionCommand, OperationResult>
    {
        private readonly IPredictionRepository _predictions;
        private readonly IScoreboardRepository _scoreboards;
        private readonly IUserProvider _currentUser;
        private readonly IUnitOfWork _unitOfWork;

        public RemoveMyPredictionCommandHandler(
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

        public async Task<OperationResult> Handle(RemoveMyPredictionCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.GetUserId();
            var owned = await _predictions.List(
                item => item.Id == request.PredictionId && item.UserId == userId,
                cancellationToken);
            var prediction = owned.FirstOrDefault();
            if (prediction == null)
            {
                return new OperationResult().AddError("Ennustust ei leitud.");
            }

            var tournamentId = prediction.Match.TournamentId;
            _predictions.Delete(prediction);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await PredictionScore.UpdateTournamentScore(_predictions, _scoreboards, userId, tournamentId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult();
        }
    }
}
