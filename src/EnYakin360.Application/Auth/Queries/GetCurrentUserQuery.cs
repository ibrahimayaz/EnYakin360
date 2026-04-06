using EnYakin360.Application.Common.Interfaces;
using EnYakin360.SharedKernel.DTOs;
using MediatR;

namespace EnYakin360.Application.Auth.Queries;

public record GetCurrentUserQuery : IRequest<UserDto?>;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, UserDto?>
{
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUser;

    public GetCurrentUserQueryHandler(IIdentityService identityService, ICurrentUserService currentUser)
    {
        _identityService = identityService;
        _currentUser = currentUser;
    }

    public async Task<UserDto?> Handle(GetCurrentUserQuery request, CancellationToken ct)
    {
        if (_currentUser.UserId is null) return null;
        return await _identityService.GetCurrentUserAsync(_currentUser.UserId.Value, ct);
    }
}
