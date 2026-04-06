using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Enums;
using EnYakin360.Domain.Exceptions;
using EnYakin360.SharedKernel.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Application.Admin.Commands;

public record ApproveProviderCommand(Guid ProviderId) : IRequest<Result>;

public class ApproveProviderCommandHandler : IRequestHandler<ApproveProviderCommand, Result>
{
    private readonly IApplicationDbContext _db;
    private readonly IMessagePublisher _publisher;

    public ApproveProviderCommandHandler(IApplicationDbContext db, IMessagePublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task<Result> Handle(ApproveProviderCommand request, CancellationToken ct)
    {
        var provider = await _db.ServiceProviderProfiles
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == request.ProviderId, ct)
            ?? throw new NotFoundException("ServiceProviderProfile", request.ProviderId);

        if (provider.Status != ProviderStatus.PendingApproval && provider.Status != ProviderStatus.RevisionRequired)
            return Result.Failure("Bu sağlayıcı onay durumunda değil.");

        provider.Status = ProviderStatus.Active;
        provider.ActivatedAt = DateTime.UtcNow;
        provider.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        await _publisher.PublishAsync("enyakin360.notifications", "notification.push",
            new { UserId = provider.UserId, Title = "Hesabınız Onaylandı", Body = "Profiliniz onaylandı, artık platformda yayındasınız!" }, ct);

        await _publisher.PublishAsync("enyakin360.notifications", "notification.sms",
            new { PhoneNumber = provider.User.PhoneNumber, Message = "EnYakin360: Hesabınız onaylandı. Artık platformda aktifsiniz." }, ct);

        return Result.Success();
    }
}
