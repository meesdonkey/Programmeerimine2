using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Security;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommandHandler : IRequestHandler<SaveUserCommand, OperationResult<int>>
    {
        private readonly IUserRepository _users;
        private readonly IUnitOfWork _unitOfWork;

        public SaveUserCommandHandler(IUserRepository users, IUnitOfWork unitOfWork)
        {
            _users = users;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(SaveUserCommand request, CancellationToken cancellationToken)
        {
            User user;

            if (request.Id == null || request.Id <= 0)
            {
                user = new User();
                _users.Add(user);
            }
            else
            {
                user = await _users.Get(request.Id.Value, cancellationToken);
                if (user == null)
                {
                    return new OperationResult<int>().AddError("Kasutajat ei leitud.");
                }
            }

            user.UserName = request.UserName;
            user.Password = PasswordHelper.Hash(request.Password);
            user.IsAdmin = request.IsAdmin;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult<int>(user.Id);
        }
    }
}
