using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Teams
{
    public class ListFilesQueryValidator : AbstractValidator<ListFilesQuery>
    {
        public ListFilesQueryValidator(ApplicationDbContext context)
        {
            RuleFor(query => query.TeamId).GreaterThan(0);
            RuleFor(query => query.TeamId)
                .Must(id => context.Teams.Any(item => item.Id == id))
                .WithMessage("Võistkonda ei leitud.");
        }
    }
}
