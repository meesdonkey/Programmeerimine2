using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class SaveTournamentCommandHandler : IRequestHandler<SaveTournamentCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;

        public SaveTournamentCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<int>> Handle(SaveTournamentCommand request, CancellationToken cancellationToken)
        {
            Tournament tournament;

            if (request.Id == null || request.Id <= 0)
            {
                tournament = new Tournament();
                _context.Tournaments.Add(tournament);
            }
            else
            {
                tournament = await _context.Tournaments
                    .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

                if (tournament == null)
                {
                    return new OperationResult<int>().AddError("Turniiri ei leitud.");
                }
            }

            tournament.Name = request.Name;
            await _context.SaveChangesAsync(cancellationToken);

            return new OperationResult<int>(tournament.Id);
        }
    }
}
