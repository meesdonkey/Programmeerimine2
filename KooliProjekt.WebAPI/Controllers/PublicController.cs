using System.Threading.Tasks;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetMyProfile()
        {
            var result = await _mediator.Send(new GetMyProfileQuery());
            return Result(result);
        }

        [HttpPost("profile")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateMyProfileCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpGet("tournaments")]
        public async Task<IActionResult> BrowseTournaments([FromQuery] BrowseTournamentsQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("matches")]
        public async Task<IActionResult> BrowseMatches([FromQuery] BrowseMatchesQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("teams")]
        public async Task<IActionResult> BrowseTeams([FromQuery] BrowseTeamsQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("leaderboard")]
        public async Task<IActionResult> BrowseLeaderboard([FromQuery] BrowseLeaderboardQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("teams/{id}/photos")]
        public async Task<IActionResult> BrowseTeamPhotos(int id)
        {
            var result = await _mediator.Send(new BrowseTeamPhotosQuery { TeamId = id });
            return Result(result);
        }

        [HttpGet("teams/{id}/photos/{fileName}")]
        public async Task<IActionResult> OpenTeamPhoto(int id, string fileName)
        {
            var result = await _mediator.Send(new OpenTeamPhotoQuery
            {
                TeamId = id,
                FileName = fileName
            });

            if (result.HasErrors || result.Value == null)
            {
                return Result(result);
            }

            return File(result.Value, "application/octet-stream", fileName);
        }

        [HttpPost("predictions")]
        public async Task<IActionResult> SubmitPrediction([FromBody] SubmitPredictionCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpPost("predictions/change")]
        public async Task<IActionResult> ChangeMyPrediction([FromBody] ChangeMyPredictionCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("predictions/{id}")]
        public async Task<IActionResult> RemoveMyPrediction(int id)
        {
            var result = await _mediator.Send(new RemoveMyPredictionCommand { PredictionId = id });
            return Result(result);
        }

        [HttpGet("my-predictions")]
        public async Task<IActionResult> ListMyPredictions([FromQuery] ListMyPredictionsQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("my-results")]
        public async Task<IActionResult> ListMyResults([FromQuery] ListMyResultsQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }
    }
}
