using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Predictions
{
    public class SavePredictionCommandValidator : AbstractValidator<SavePredictionCommand>
    {
        public SavePredictionCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.Team1Score).GreaterThanOrEqualTo(0);
            RuleFor(command => command.Team2Score).GreaterThanOrEqualTo(0);
            RuleFor(command => command.Points)
                .Must(points => points == 0 || points == 2 || points == 5)
                .WithMessage("Punktid saavad olla 0, 2 või 5.");

            RuleFor(command => command.MatchId).GreaterThan(0);
            RuleFor(command => command.MatchId)
                .Must(id => context.Matches.Any(item => item.Id == id))
                .WithMessage("Mängu ei leitud.");

            RuleFor(command => command.UserId).GreaterThan(0);
            RuleFor(command => command.UserId)
                .Must(id => context.Users.Any(item => item.Id == id))
                .WithMessage("Kasutajat ei leitud.");

            RuleFor(command => command.Points)
                .Must((command, points) =>
                {
                    var match = context.Matches.FirstOrDefault(item => item.Id == command.MatchId);
                    if (match == null)
                    {
                        return true;
                    }

                    return points == PointsFor(command.Team1Score, command.Team2Score, match.Team1Score, match.Team2Score);
                })
                .WithMessage("Punktid ei vasta mängu tulemusele.");

            RuleFor(command => command.Id)
                .Must(id => id == null || id <= 0 || context.Predictions.Any(item => item.Id == id))
                .WithMessage("Ennustust ei leitud.");
        }

        private static int PointsFor(int predicted1, int predicted2, int actual1, int actual2)
        {
            if (predicted1 == actual1 && predicted2 == actual2)
            {
                return 5;
            }

            if (Math.Sign(predicted1 - predicted2) == Math.Sign(actual1 - actual2))
            {
                return 2;
            }

            return 0;
        }
    }
}
