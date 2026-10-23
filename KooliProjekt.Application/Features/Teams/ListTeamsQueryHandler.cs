using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Teams
{
    public class ListTeamsQueryHandler : IRequestHandler<ListTeamsQuery, OperationResult<PagedResult<TeamDto>>>
    {
        private readonly ApplicationDbContext _context;

        public ListTeamsQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<PagedResult<TeamDto>>> Handle(ListTeamsQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.Teams
                .AsNoTracking()
                .OrderBy(item => item.Name)
                .Select(item => new TeamDto
                {
                    Id = item.Id,
                    Name = item.Name
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return new OperationResult<PagedResult<TeamDto>>(result);
        }
    }
}
