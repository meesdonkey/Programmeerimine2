using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Teams
{
    public class SaveTeamCommandHandler : IRequestHandler<SaveTeamCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;

        public SaveTeamCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<int>> Handle(SaveTeamCommand request, CancellationToken cancellationToken)
        {
            Team team;

            if (request.Id == null || request.Id <= 0)
            {
                team = new Team();
                _context.Teams.Add(team);
            }
            else
            {
                team = await _context.Teams
                    .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

                if (team == null)
                {
                    return new OperationResult<int>().AddError("Võistkonda ei leitud.");
                }
            }

            team.Name = request.Name;
            await _context.SaveChangesAsync(cancellationToken);

            return new OperationResult<int>(team.Id);
        }
    }
}
