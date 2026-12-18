using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommandHandler : IRequestHandler<SaveUserCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;

        public SaveUserCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<int>> Handle(SaveUserCommand request, CancellationToken cancellationToken)
        {
            User user;

            if (request.Id == null || request.Id <= 0)
            {
                user = new User();
                _context.Users.Add(user);
            }
            else
            {
                user = await _context.Users
                    .FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

                if (user == null)
                {
                    return new OperationResult<int>().AddError("Kasutajat ei leitud.");
                }
            }

            user.UserName = request.UserName;
            user.Password = PasswordHelper.Hash(request.Password);
            user.IsAdmin = request.IsAdmin;
            await _context.SaveChangesAsync(cancellationToken);

            return new OperationResult<int>(user.Id);
        }
    }
}
