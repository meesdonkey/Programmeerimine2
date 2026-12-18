using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, OperationResult<UserDto>>
    {
        private readonly IUserRepository _users;

        public GetUserQueryHandler(IUserRepository users)
        {
            _users = users;
        }

        public async Task<OperationResult<UserDto>> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            var user = await _users.Get(request.Id, cancellationToken);
            if (user == null)
            {
                return new OperationResult<UserDto>(null);
            }

            return new OperationResult<UserDto>(new UserDto
            {
                Id = user.Id,
                UserName = user.UserName
            });
        }
    }
}
