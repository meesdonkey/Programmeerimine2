using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Predictions
{
    public class DeletePredictionCommandHandler : IRequestHandler<DeletePredictionCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;

        public DeletePredictionCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult> Handle(DeletePredictionCommand request, CancellationToken cancellationToken)
        {
            var prediction = await _context.Predictions
                .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

            if (prediction == null)
            {
                return new OperationResult().AddError("Ennustust ei leitud.");
            }

            _context.Predictions.Remove(prediction);
            await _context.SaveChangesAsync(cancellationToken);

            return new OperationResult();
        }
    }
}
