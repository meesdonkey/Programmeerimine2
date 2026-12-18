using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Features.Matches;
using KooliProjekt.Application.Features.Scoreboards;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Security;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class BrowseTournamentsQuery : IRequest<OperationResult<PagedResult<TournamentDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class BrowseTournamentsQueryValidator : AbstractValidator<BrowseTournamentsQuery>
    {
        public BrowseTournamentsQueryValidator()
        {
            RuleFor(query => query.Page).GreaterThan(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        }
    }

    public class BrowseTournamentsQueryHandler : IRequestHandler<BrowseTournamentsQuery, OperationResult<PagedResult<TournamentDto>>>
    {
        private readonly ITournamentRepository _tournaments;
        private readonly IUserProvider _currentUser;

        public BrowseTournamentsQueryHandler(ITournamentRepository tournaments, IUserProvider currentUser)
        {
            _tournaments = tournaments;
            _currentUser = currentUser;
        }

        public async Task<OperationResult<PagedResult<TournamentDto>>> Handle(BrowseTournamentsQuery request, CancellationToken cancellationToken)
        {
            _currentUser.GetUserId();
            var tournaments = await _tournaments.List(cancellationToken);
            var dtos = tournaments
                .OrderBy(item => item.Name)
                .Select(item => new TournamentDto
                {
                    Id = item.Id,
                    Name = item.Name,
                    MatchCount = item.Matches.Count
                });

            return new OperationResult<PagedResult<TournamentDto>>(dtos.ToPagedResult(request.Page, request.PageSize));
        }
    }

    public class BrowseMatchesQuery : IRequest<OperationResult<PagedResult<MatchDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int? TournamentId { get; set; }
    }

    public class BrowseMatchesQueryValidator : AbstractValidator<BrowseMatchesQuery>
    {
        public BrowseMatchesQueryValidator(ApplicationDbContext context)
        {
            RuleFor(query => query.Page).GreaterThan(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
            RuleFor(query => query.TournamentId)
                .Must(id => id == null || id > 0 && context.Tournaments.Any(item => item.Id == id))
                .WithMessage("Turniiri ei leitud.");
        }
    }

    public class BrowseMatchesQueryHandler : IRequestHandler<BrowseMatchesQuery, OperationResult<PagedResult<MatchDto>>>
    {
        private readonly IMatchRepository _matches;
        private readonly IUserProvider _currentUser;

        public BrowseMatchesQueryHandler(IMatchRepository matches, IUserProvider currentUser)
        {
            _matches = matches;
            _currentUser = currentUser;
        }

        public async Task<OperationResult<PagedResult<MatchDto>>> Handle(BrowseMatchesQuery request, CancellationToken cancellationToken)
        {
            _currentUser.GetUserId();
            var matches = request.TournamentId == null
                ? await _matches.List(cancellationToken)
                : await _matches.List(item => item.TournamentId == request.TournamentId, cancellationToken);
            var dtos = matches
                .OrderBy(item => item.Date)
                .ThenBy(item => item.Id)
                .Select(ListMatchesQueryHandler.ToDto);

            return new OperationResult<PagedResult<MatchDto>>(dtos.ToPagedResult(request.Page, request.PageSize));
        }
    }

    public class BrowseTeamsQuery : IRequest<OperationResult<PagedResult<TeamDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class BrowseTeamsQueryValidator : AbstractValidator<BrowseTeamsQuery>
    {
        public BrowseTeamsQueryValidator()
        {
            RuleFor(query => query.Page).GreaterThan(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        }
    }

    public class BrowseTeamsQueryHandler : IRequestHandler<BrowseTeamsQuery, OperationResult<PagedResult<TeamDto>>>
    {
        private readonly ITeamRepository _teams;
        private readonly IUserProvider _currentUser;

        public BrowseTeamsQueryHandler(ITeamRepository teams, IUserProvider currentUser)
        {
            _teams = teams;
            _currentUser = currentUser;
        }

        public async Task<OperationResult<PagedResult<TeamDto>>> Handle(BrowseTeamsQuery request, CancellationToken cancellationToken)
        {
            _currentUser.GetUserId();
            var teams = await _teams.List(cancellationToken);
            var dtos = teams
                .OrderBy(item => item.Name)
                .Select(item => new TeamDto
                {
                    Id = item.Id,
                    Name = item.Name
                });

            return new OperationResult<PagedResult<TeamDto>>(dtos.ToPagedResult(request.Page, request.PageSize));
        }
    }

    public class BrowseLeaderboardQuery : IRequest<OperationResult<PagedResult<ScoreboardDto>>>
    {
        public int TournamentId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class BrowseLeaderboardQueryValidator : AbstractValidator<BrowseLeaderboardQuery>
    {
        public BrowseLeaderboardQueryValidator(ApplicationDbContext context)
        {
            RuleFor(query => query.Page).GreaterThan(0);
            RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
            RuleFor(query => query.TournamentId).GreaterThan(0);
            RuleFor(query => query.TournamentId)
                .Must(id => context.Tournaments.Any(item => item.Id == id))
                .WithMessage("Turniiri ei leitud.");
        }
    }

    public class BrowseLeaderboardQueryHandler : IRequestHandler<BrowseLeaderboardQuery, OperationResult<PagedResult<ScoreboardDto>>>
    {
        private readonly IScoreboardRepository _scoreboards;
        private readonly IUserProvider _currentUser;

        public BrowseLeaderboardQueryHandler(IScoreboardRepository scoreboards, IUserProvider currentUser)
        {
            _scoreboards = scoreboards;
            _currentUser = currentUser;
        }

        public async Task<OperationResult<PagedResult<ScoreboardDto>>> Handle(BrowseLeaderboardQuery request, CancellationToken cancellationToken)
        {
            _currentUser.GetUserId();
            var rows = await _scoreboards.List(item => item.TournamentId == request.TournamentId, cancellationToken);
            var dtos = rows
                .OrderByDescending(item => item.Score)
                .ThenBy(item => item.User.UserName)
                .Select(ListScoreboardsQueryHandler.ToDto);

            return new OperationResult<PagedResult<ScoreboardDto>>(dtos.ToPagedResult(request.Page, request.PageSize));
        }
    }

    public class BrowseTeamPhotosQuery : IRequest<OperationResult<IList<string>>>
    {
        public int TeamId { get; set; }
    }

    public class BrowseTeamPhotosQueryValidator : AbstractValidator<BrowseTeamPhotosQuery>
    {
        public BrowseTeamPhotosQueryValidator(ApplicationDbContext context)
        {
            RuleFor(query => query.TeamId).GreaterThan(0);
            RuleFor(query => query.TeamId)
                .Must(id => context.Teams.Any(item => item.Id == id))
                .WithMessage("Võistkonda ei leitud.");
        }
    }

    public class BrowseTeamPhotosQueryHandler : IRequestHandler<BrowseTeamPhotosQuery, OperationResult<IList<string>>>
    {
        private readonly IFileClient _files;
        private readonly IUserProvider _currentUser;

        public BrowseTeamPhotosQueryHandler(IFileClient files, IUserProvider currentUser)
        {
            _files = files;
            _currentUser = currentUser;
        }

        public async Task<OperationResult<IList<string>>> Handle(BrowseTeamPhotosQuery request, CancellationToken cancellationToken)
        {
            _currentUser.GetUserId();
            var names = await _files.List(FileStore.TeamFolder(request.TeamId));
            return new OperationResult<IList<string>>(names);
        }
    }

    public class OpenTeamPhotoQuery : IRequest<OperationResult<byte[]>>
    {
        public int TeamId { get; set; }
        public string FileName { get; set; }
    }

    public class OpenTeamPhotoQueryValidator : AbstractValidator<OpenTeamPhotoQuery>
    {
        public OpenTeamPhotoQueryValidator()
        {
            RuleFor(query => query.TeamId).GreaterThan(0);
            RuleFor(query => query.FileName).NotEmpty();
            RuleFor(query => query.FileName)
                .Must(name => string.IsNullOrEmpty(name) || FileStore.IsPlainFileName(name))
                .WithMessage("Failinimi ei tohi sisaldada kausta.");
        }
    }

    public class OpenTeamPhotoQueryHandler : IRequestHandler<OpenTeamPhotoQuery, OperationResult<byte[]>>
    {
        private readonly IFileClient _files;
        private readonly IUserProvider _currentUser;

        public OpenTeamPhotoQueryHandler(IFileClient files, IUserProvider currentUser)
        {
            _files = files;
            _currentUser = currentUser;
        }

        public async Task<OperationResult<byte[]>> Handle(OpenTeamPhotoQuery request, CancellationToken cancellationToken)
        {
            _currentUser.GetUserId();
            var stream = await _files.Get(request.FileName, FileStore.TeamFolder(request.TeamId));
            if (stream == null)
            {
                return new OperationResult<byte[]>(null);
            }

            using (stream)
            {
                using var memory = new System.IO.MemoryStream();
                await stream.CopyToAsync(memory, cancellationToken);
                return new OperationResult<byte[]>(memory.ToArray());
            }
        }
    }
}
