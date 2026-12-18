using System.IO;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class GetFileCommandHandler : IRequestHandler<GetFileCommand, OperationResult<byte[]>>
    {
        private readonly IFileClient _fileClient;

        public GetFileCommandHandler(IFileClient fileClient)
        {
            _fileClient = fileClient;
        }

        public async Task<OperationResult<byte[]>> Handle(GetFileCommand request, CancellationToken cancellationToken)
        {
            var stream = await _fileClient.Get(request.FileName, FileStore.TeamFolder(request.TeamId));
            if (stream == null)
            {
                return new OperationResult<byte[]>(null);
            }

            using (stream)
            {
                using var memory = new MemoryStream();
                await stream.CopyToAsync(memory, cancellationToken);
                return new OperationResult<byte[]>(memory.ToArray());
            }
        }
    }
}
