using System.IO;
using System.Threading.Tasks;
using KooliProjekt.Application.Features.Teams;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class TeamsController : AdminApiBaseController
    {
        private readonly IMediator _mediator;

        public TeamsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] ListTeamsQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _mediator.Send(new GetTeamQuery { Id = id });
            return Result(result);
        }

        [HttpGet("{id}/files")]
        public async Task<IActionResult> ListFiles(int id)
        {
            var result = await _mediator.Send(new ListFilesQuery { TeamId = id });
            return Result(result);
        }

        [HttpGet("{id}/files/{fileName}")]
        public async Task<IActionResult> GetFile(int id, string fileName)
        {
            var result = await _mediator.Send(new GetFileCommand
            {
                TeamId = id,
                FileName = fileName
            });

            if (result.HasErrors || result.Value == null)
            {
                return Result(result);
            }

            return File(result.Value, ContentType(fileName), fileName);
        }

        [HttpPost("{id}/files")]
        public async Task<IActionResult> AddFile(int id, IFormFile file)
        {
            byte[] content = null;
            if (file != null)
            {
                using var memory = new MemoryStream();
                await file.CopyToAsync(memory);
                content = memory.ToArray();
            }

            var result = await _mediator.Send(new AddFileCommand
            {
                TeamId = id,
                FileName = file == null ? null : file.FileName,
                Content = content
            });
            return Result(result);
        }

        [HttpDelete("{id}/files/{fileName}")]
        public async Task<IActionResult> DeleteFile(int id, string fileName)
        {
            var result = await _mediator.Send(new DeleteFileCommand
            {
                TeamId = id,
                FileName = fileName
            });
            return Result(result);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] SaveTeamCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteTeamCommand { Id = id });
            return Result(result);
        }

        private static string ContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName);
            if (extension.Equals(".png", System.StringComparison.OrdinalIgnoreCase))
            {
                return "image/png";
            }

            if (extension.Equals(".gif", System.StringComparison.OrdinalIgnoreCase))
            {
                return "image/gif";
            }

            if (extension.Equals(".webp", System.StringComparison.OrdinalIgnoreCase))
            {
                return "image/webp";
            }

            return "image/jpeg";
        }
    }
}
