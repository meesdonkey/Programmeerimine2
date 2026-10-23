using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Teams
{
    public class GetTeamQueryHandler : IRequestHandler<GetTeamQuery, OperationResult<TeamDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetTeamQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<TeamDto>> Handle(GetTeamQuery request, CancellationToken cancellationToken)
        {
            var team = await _context.Teams
                .AsNoTracking()
                .Where(item => item.Id == request.Id)
                .Select(item => new TeamDto
                {
                    Id = item.Id,
                    Name = item.Name
                })
                .FirstOrDefaultAsync(cancellationToken);

            return new OperationResult<TeamDto>(team);
        }
    }
}
