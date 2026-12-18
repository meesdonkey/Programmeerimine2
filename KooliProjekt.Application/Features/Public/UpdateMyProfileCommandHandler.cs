using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Security;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class UpdateMyProfileCommandHandler : IRequestHandler<UpdateMyProfileCommand, OperationResult>
    {
        private readonly IUserRepository _users;
        private readonly IUserProvider _currentUser;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateMyProfileCommandHandler(IUserRepository users, IUserProvider currentUser, IUnitOfWork unitOfWork)
        {
            _users = users;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(UpdateMyProfileCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.GetUserId();
            var sameName = await _users.List(item => item.UserName == request.UserName && item.Id != userId, cancellationToken);
            if (sameName.Any())
            {
                return new OperationResult().AddError("See kasutajanimi on juba võetud.");
            }

            var user = await _users.Get(userId, cancellationToken);
            user.UserName = request.UserName;
            if (!string.IsNullOrEmpty(request.Password))
            {
                user.Password = PasswordHelper.Hash(request.Password);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult();
        }
    }
}
