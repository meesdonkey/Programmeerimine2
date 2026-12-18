using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class ListTournamentsQuery : IRequest<OperationResult<PagedResult<TournamentDto>>>
    {
        public string Name { get; set; }
        public int? MinMatchCount { get; set; }
        public int? MaxMatchCount { get; set; }
        public bool? IsEmpty { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
