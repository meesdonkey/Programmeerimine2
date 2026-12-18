using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Matches
{
    public class DeleteMatchCommandHandler : IRequestHandler<DeleteMatchCommand, OperationResult>
    {
        private readonly IMatchRepository _matches;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteMatchCommandHandler(IMatchRepository matches, IUnitOfWork unitOfWork)
        {
            _matches = matches;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(DeleteMatchCommand request, CancellationToken cancellationToken)
        {
            var match = await _matches.Get(request.Id, cancellationToken);
            if (match == null)
            {
                return new OperationResult().AddError("Mängu ei leitud.");
            }

            _matches.Delete(match);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult();
        }
    }
}
