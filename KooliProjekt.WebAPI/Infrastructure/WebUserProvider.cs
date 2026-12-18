using System;
using System.Security.Claims;
using KooliProjekt.Application.Infrastructure.Security;
using Microsoft.AspNetCore.Http;

namespace KooliProjekt.WebAPI.Infrastructure
{
    public class WebUserProvider : IUserProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public WebUserProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int GetUserId()
        {
            var claim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null)
            {
                throw new InvalidOperationException("Kasutaja identifikaator puudub.");
            }

            return int.Parse(claim.Value);
        }

        public string GetUserName()
        {
            var claim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name);
            if (claim == null)
            {
                throw new InvalidOperationException("Kasutajanimi puudub.");
            }

            return claim.Value;
        }
    }
}
