using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Predictions
{
    public class SavePredictionCommandHandler : IRequestHandler<SavePredictionCommand, OperationResult<int>>
    {
        private readonly IPredictionRepository _predictions;
        private readonly IUnitOfWork _unitOfWork;

        public SavePredictionCommandHandler(IPredictionRepository predictions, IUnitOfWork unitOfWork)
        {
            _predictions = predictions;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SavePredictionCommand request, CancellationToken cancellationToken)
        {
            Prediction prediction;

            if (request.Id == null || request.Id <= 0)
            {
                prediction = new Prediction();
                _predictions.Add(prediction);
            }
            else
            {
                prediction = await _predictions.Get(request.Id.Value, cancellationToken);
                if (prediction == null)
                {
                    return new OperationResult<int>().AddError("Ennustust ei leitud.");
                }
            }

            prediction.Team1Score = request.Team1Score;
            prediction.Team2Score = request.Team2Score;
            prediction.Points = request.Points;
            prediction.MatchId = request.MatchId;
            prediction.UserId = request.UserId;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult<int>(prediction.Id);
        }
    }
}
