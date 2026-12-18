using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class DeleteTournamentCommandHandler : IRequestHandler<DeleteTournamentCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;

        public DeleteTournamentCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult> Handle(DeleteTournamentCommand request, CancellationToken cancellationToken)
        {
            var tournament = await _context.Tournaments
                .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

            if (tournament == null)
            {
                return new OperationResult().AddError("Turniiri ei leitud.");
            }

            _context.Tournaments.Remove(tournament);
            await _context.SaveChangesAsync(cancellationToken);

            return new OperationResult();
        }
    }
}
