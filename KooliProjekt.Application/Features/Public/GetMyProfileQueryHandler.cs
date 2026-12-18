using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Security;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery, OperationResult<MyProfileDto>>
    {
        private readonly IUserRepository _users;
        private readonly IUserProvider _currentUser;

        public GetMyProfileQueryHandler(IUserRepository users, IUserProvider currentUser)
        {
            _users = users;
            _currentUser = currentUser;
        }

        public async Task<OperationResult<MyProfileDto>> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
        {
            var user = await _users.Get(_currentUser.GetUserId(), cancellationToken);
            if (user == null)
            {
                return new OperationResult<MyProfileDto>(null);
            }

            return new OperationResult<MyProfileDto>(new MyProfileDto
            {
                Id = user.Id,
                UserName = user.UserName
            });
        }
    }
}
