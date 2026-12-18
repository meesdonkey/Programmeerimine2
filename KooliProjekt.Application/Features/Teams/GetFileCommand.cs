using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class GetFileCommand : IRequest<OperationResult<byte[]>>
    {
        public int TeamId { get; set; }
        public string FileName { get; set; }
    }
}
