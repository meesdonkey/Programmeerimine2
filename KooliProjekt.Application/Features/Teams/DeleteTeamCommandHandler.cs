using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Teams
{
    public class DeleteTeamCommandHandler : IRequestHandler<DeleteTeamCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;

        public DeleteTeamCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult> Handle(DeleteTeamCommand request, CancellationToken cancellationToken)
        {
            var team = await _context.Teams
                .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

            if (team == null)
            {
                return new OperationResult().AddError("Võistkonda ei leitud.");
            }

            _context.Teams.Remove(team);
            await _context.SaveChangesAsync(cancellationToken);

            return new OperationResult();
        }
    }
}
