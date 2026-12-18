using System.Threading.Tasks;
using KooliProjekt.Application.Features.Scoreboards;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class ScoreboardsController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public ScoreboardsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] ListScoreboardsQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int? id)
        {
            if (id == null || id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(new GetScoreboardQuery { Id = id.Value });
            return Result(result);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] SaveScoreboardCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteScoreboardCommand { Id = id });
            return Result(result);
        }
    }
}
