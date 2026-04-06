using EnYakin360.Application.Common.Interfaces;
using EnYakin360.SharedKernel.DTOs;
using MediatR;

namespace EnYakin360.Application.Auth.Commands;

public record GoogleLoginCommand(string IdToken) : IRequest<Result<AuthResponse>>;

public class GoogleLoginCommandHandler : IRequestHandler<GoogleLoginCommand, Result<AuthResponse>>
{
    private readonly IIdentityService _identityService;

    public GoogleLoginCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result<AuthResponse>> Handle(GoogleLoginCommand request, CancellationToken ct)
    {
        return await _identityService.GoogleLoginAsync(new GoogleLoginRequest(request.IdToken), ct);
    }
}
