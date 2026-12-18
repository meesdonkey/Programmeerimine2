using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Predictions
{
    public class DeletePredictionCommandHandler : IRequestHandler<DeletePredictionCommand, OperationResult>
    {
        private readonly IPredictionRepository _predictions;
        private readonly IUnitOfWork _unitOfWork;

        public DeletePredictionCommandHandler(IPredictionRepository predictions, IUnitOfWork unitOfWork)
        {
            _predictions = predictions;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(DeletePredictionCommand request, CancellationToken cancellationToken)
        {
            var prediction = await _predictions.Get(request.Id, cancellationToken);
            if (prediction == null)
            {
                return new OperationResult().AddError("Ennustust ei leitud.");
            }

            _predictions.Delete(prediction);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult();
        }
    }
}
