using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Matches
{
    public class DeleteMatchCommandHandler : IRequestHandler<DeleteMatchCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;

        public DeleteMatchCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult> Handle(DeleteMatchCommand request, CancellationToken cancellationToken)
        {
            var match = await _context.Matches
                .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

            if (match == null)
            {
                return new OperationResult().AddError("Mängu ei leitud.");
            }

            _context.Matches.Remove(match);
            await _context.SaveChangesAsync(cancellationToken);

            return new OperationResult();
        }
    }
}
