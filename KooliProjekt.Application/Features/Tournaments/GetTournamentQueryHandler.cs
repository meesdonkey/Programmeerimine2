using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class GetTournamentQueryHandler : IRequestHandler<GetTournamentQuery, OperationResult<TournamentDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetTournamentQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<TournamentDto>> Handle(GetTournamentQuery request, CancellationToken cancellationToken)
        {
            var tournament = await _context.Tournaments
                .AsNoTracking()
                .Where(item => item.Id == request.Id)
                .Select(item => new TournamentDto
                {
                    Id = item.Id,
                    Name = item.Name,
                    MatchCount = item.Matches.Count
                })
                .FirstOrDefaultAsync(cancellationToken);

            return new OperationResult<TournamentDto>(tournament);
        }
    }
}
