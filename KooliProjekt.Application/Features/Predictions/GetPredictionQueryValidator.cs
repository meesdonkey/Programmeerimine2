using FluentValidation;

namespace KooliProjekt.Application.Features.Predictions
{
    public class GetPredictionQueryValidator : AbstractValidator<GetPredictionQuery>
    {
        public GetPredictionQueryValidator()
        {
            RuleFor(query => query.Id).GreaterThan(0);
        }
    }
}
