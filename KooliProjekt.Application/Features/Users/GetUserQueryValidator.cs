using FluentValidation;

namespace KooliProjekt.Application.Features.Users
{
    public class GetUserQueryValidator : AbstractValidator<GetUserQuery>
    {
        public GetUserQueryValidator()
        {
            RuleFor(query => query.Id).GreaterThan(0);
        }
    }
}
