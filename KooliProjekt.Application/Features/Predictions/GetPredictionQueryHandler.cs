using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Predictions
{
    public class GetPredictionQueryHandler : IRequestHandler<GetPredictionQuery, OperationResult<PredictionDto>>
    {
        private readonly IPredictionRepository _predictions;

        public GetPredictionQueryHandler(IPredictionRepository predictions)
        {
            _predictions = predictions;
        }

        public async Task<OperationResult<PredictionDto>> Handle(GetPredictionQuery request, CancellationToken cancellationToken)
        {
            var prediction = await _predictions.Get(request.Id, cancellationToken);
            if (prediction == null)
            {
                return new OperationResult<PredictionDto>(null);
            }

            return new OperationResult<PredictionDto>(ListPredictionsQueryHandler.ToDto(prediction));
        }
    }
}
