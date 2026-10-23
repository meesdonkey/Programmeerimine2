using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Users
{
    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, OperationResult<UserDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetUserQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<UserDto>> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            var user = await _context.Users
                .AsNoTracking()
                .Where(item => item.Id == request.Id)
                .Select(item => new UserDto
                {
                    Id = item.Id,
                    UserName = item.UserName
                })
                .FirstOrDefaultAsync(cancellationToken);

            return new OperationResult<UserDto>(user);
        }
    }
}
