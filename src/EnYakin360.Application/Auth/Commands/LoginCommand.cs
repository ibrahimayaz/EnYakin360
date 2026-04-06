using EnYakin360.Application.Common.Interfaces;
using EnYakin360.SharedKernel.DTOs;
using MediatR;

namespace EnYakin360.Application.Auth.Commands;

public record LoginCommand(string PhoneNumber, string Password) : IRequest<Result<AuthResponse>>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly IIdentityService _identityService;

    public LoginCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken ct)
    {
        return await _identityService.LoginAsync(new LoginRequest(request.PhoneNumber, request.Password), ct);
    }
}
