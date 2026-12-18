using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class GetMyProfileQuery : IRequest<OperationResult<MyProfileDto>>
    {
    }
}
