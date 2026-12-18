using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Security;
using MediatR;

namespace KooliProjekt.Application.Features.Auth
{
    public class AuthenticateCommandHandler : IRequestHandler<AuthenticateCommand, OperationResult<string>>
    {
        private readonly IUserRepository _users;
        private readonly JwtTokenBuilder _tokenBuilder;

        public AuthenticateCommandHandler(IUserRepository users, JwtTokenBuilder tokenBuilder)
        {
            _users = users;
            _tokenBuilder = tokenBuilder;
        }

        public async Task<OperationResult<string>> Handle(AuthenticateCommand request, CancellationToken cancellationToken)
        {
            var users = await _users.List(item => item.UserName == request.UserName, cancellationToken);
            var user = users.FirstOrDefault();

            if (user == null || !PasswordHelper.Verify(request.Password, user.Password))
            {
                return new OperationResult<string>().AddError("Vale kasutajanimi või parool.");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName)
            };

            if (user.IsAdmin)
            {
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            }

            return new OperationResult<string>(_tokenBuilder.Build(claims));
        }
    }
}
