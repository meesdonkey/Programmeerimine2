using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Predictions
{
    public class DeletePredictionCommandValidator : AbstractValidator<DeletePredictionCommand>
    {
        public DeletePredictionCommandValidator(ApplicationDbContext context)
        {
            RuleFor(command => command.Id).GreaterThan(0);
            RuleFor(command => command.Id)
                .Must(id => context.Predictions.Any(item => item.Id == id))
                .WithMessage("Ennustust ei leitud.");
        }
    }
}
