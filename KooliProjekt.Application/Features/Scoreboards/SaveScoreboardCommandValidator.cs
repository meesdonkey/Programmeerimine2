using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class SaveScoreboardCommandValidator : AbstractValidator<SaveScoreboardCommand>
    {
        public SaveScoreboardCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.Score).GreaterThanOrEqualTo(0);
            RuleFor(command => command.TournamentId).GreaterThan(0);
            RuleFor(command => command.TournamentId)
                .Must(id => context.Tournaments.Any(item => item.Id == id))
                .WithMessage("Turniiri ei leitud.");

            RuleFor(command => command.UserId).GreaterThan(0);
            RuleFor(command => command.UserId)
                .Must(id => context.Users.Any(item => item.Id == id))
                .WithMessage("Kasutajat ei leitud.");

            RuleFor(command => command.UserId)
                .Must((command, userId) =>
                {
                    var existing = context.Scoreboards.FirstOrDefault(item =>
                        item.UserId == userId && item.TournamentId == command.TournamentId);
                    if (existing == null)
                    {
                        return true;
                    }

                    return command.Id.HasValue && command.Id == existing.Id;
                })
                .WithMessage("Sellel kasutajal on sellel turniiril juba punktirida.");

            RuleFor(command => command.Id)
                .Must(id => id == null || id <= 0 || context.Scoreboards.Any(item => item.Id == id))
                .WithMessage("Punktirida ei leitud.");
        }
    }
}
