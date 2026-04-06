using EnYakin360.Application.Common.Interfaces;
using EnYakin360.SharedKernel.DTOs;
using MediatR;

namespace EnYakin360.Application.Auth.Commands;

public record VerifyOtpCommand(string PhoneNumber, string OtpCode) : IRequest<Result>;

public class VerifyOtpCommandHandler : IRequestHandler<VerifyOtpCommand, Result>
{
    private readonly IIdentityService _identityService;

    public VerifyOtpCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<Result> Handle(VerifyOtpCommand request, CancellationToken ct)
    {
        return await _identityService.VerifyOtpAsync(new VerifyOtpRequest(request.PhoneNumber, request.OtpCode), ct);
    }
}
