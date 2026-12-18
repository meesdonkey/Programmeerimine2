using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Predictions
{
    public class SavePredictionCommandHandler : IRequestHandler<SavePredictionCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;

        public SavePredictionCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<int>> Handle(SavePredictionCommand request, CancellationToken cancellationToken)
        {
            Prediction prediction;

            if (request.Id == null || request.Id <= 0)
            {
                prediction = new Prediction();
                _context.Predictions.Add(prediction);
            }
            else
            {
                prediction = await _context.Predictions
                    .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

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
            await _context.SaveChangesAsync(cancellationToken);

            return new OperationResult<int>(prediction.Id);
        }
    }
}
