using EnYakin360.Application.Common.Interfaces;
using EnYakin360.SharedKernel.DTOs;
using MediatR;

namespace EnYakin360.Application.Auth.Commands;

public record RegisterCommand(string FirstName, string LastName, string PhoneNumber, string Password, string? Email) : IRequest<Result<AuthResponse>>;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<AuthResponse>>
{
    private readonly IIdentityService _identityService;

    public RegisterCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result<AuthResponse>> Handle(RegisterCommand request, CancellationToken ct)
    {
        return await _identityService.RegisterAsync(
            new RegisterRequest(request.FirstName, request.LastName, request.PhoneNumber, request.Password, request.Email), ct);
    }
}
