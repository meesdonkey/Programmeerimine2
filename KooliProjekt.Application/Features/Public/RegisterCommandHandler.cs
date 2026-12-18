using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Security;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, OperationResult<int>>
    {
        private readonly IUserRepository _users;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterCommandHandler(IUserRepository users, IUnitOfWork unitOfWork)
        {
            _users = users;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var user = new User
            {
                UserName = request.UserName,
                Password = PasswordHelper.Hash(request.Password),
                IsAdmin = false
            };
            _users.Add(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult<int>(user.Id);
        }
    }
}
