using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Scoreboards
{
    public class DeleteScoreboardCommandHandler : IRequestHandler<DeleteScoreboardCommand, OperationResult>
    {
        private readonly IScoreboardRepository _scoreboards;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteScoreboardCommandHandler(IScoreboardRepository scoreboards, IUnitOfWork unitOfWork)
        {
            _scoreboards = scoreboards;
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(DeleteScoreboardCommand request, CancellationToken cancellationToken)
        {
            var scoreboard = await _scoreboards.Get(request.Id, cancellationToken);
            if (scoreboard == null)
            {
                return new OperationResult().AddError("Punktirida ei leitud.");
            }

            _scoreboards.Delete(scoreboard);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new OperationResult();
        }
    }
}
