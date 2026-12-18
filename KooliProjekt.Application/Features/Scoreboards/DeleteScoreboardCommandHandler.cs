using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class DeleteScoreboardCommandHandler : IRequestHandler<DeleteScoreboardCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;

        public DeleteScoreboardCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult> Handle(DeleteScoreboardCommand request, CancellationToken cancellationToken)
        {
            var scoreboard = await _context.Scoreboards
                .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

            if (scoreboard == null)
            {
                return new OperationResult().AddError("Punktirida ei leitud.");
            }

            _context.Scoreboards.Remove(scoreboard);
            await _context.SaveChangesAsync(cancellationToken);

            return new OperationResult();
        }
    }
}
