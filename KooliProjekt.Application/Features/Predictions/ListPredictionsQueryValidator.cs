using FluentValidation;

namespace KooliProjekt.Application.Features.Predictions
{
    public class ListPredictionsQueryValidator : AbstractValidator<ListPredictionsQuery>
    {
        public ListPredictionsQueryValidator()
        {
            RuleFor(query => query.Page).GreaterThan(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        }
    }
}
