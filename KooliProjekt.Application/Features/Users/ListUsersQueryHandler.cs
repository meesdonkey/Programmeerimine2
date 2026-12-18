using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserDto>>>
    {
        private readonly ApplicationDbContext _context;

        public ListUsersQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<PagedResult<UserDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.UserName))
            {
                query = query.Where(item => item.UserName.Contains(request.UserName));
            }

            if (request.HasPredictions == true)
            {
                query = query.Where(item => item.Predictions.Any());
            }
            else if (request.HasPredictions == false)
            {
                query = query.Where(item => !item.Predictions.Any());
            }

            var result = await query
                .OrderBy(item => item.Id)
                .Select(item => new UserDto
                {
                    Id = item.Id,
                    UserName = item.UserName
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return new OperationResult<PagedResult<UserDto>>(result);
        }
    }
}
