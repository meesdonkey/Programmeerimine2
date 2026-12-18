using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserDto>>>
    {
        private readonly IUserRepository _users;

        public ListUsersQueryHandler(IUserRepository users)
        {
            _users = users;
        }

        public async Task<OperationResult<PagedResult<UserDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _users.List(cancellationToken);
            var dtos = users
                .OrderBy(item => item.Id)
                .Select(item => new UserDto
                {
                    Id = item.Id,
                    UserName = item.UserName
                });

            return new OperationResult<PagedResult<UserDto>>(dtos.ToPagedResult(request.Page, request.PageSize));
        }
    }
}
