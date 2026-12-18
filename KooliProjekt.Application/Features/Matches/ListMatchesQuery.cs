using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Matches
{
    public class ListMatchesQuery : IRequest<OperationResult<PagedResult<MatchDto>>>
    {
        public int? TournamentId { get; set; }
        public int? TeamId { get; set; }
        public int? Team1Id { get; set; }
        public int? Team2Id { get; set; }
        public int? RoundId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public bool? IsDraw { get; set; }
        public bool? IsGoalless { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
