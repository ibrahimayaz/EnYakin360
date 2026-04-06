using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Entities;
using EnYakin360.Domain.Enums;
using EnYakin360.Domain.Exceptions;
using EnYakin360.SharedKernel.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Application.CallCenter.Commands;

public record AssignProviderToDispatchCommand(Guid DispatchId, Guid ProviderId, int? EstimatedArrivalMinutes) : IRequest<Result>;

public class AssignProviderToDispatchCommandHandler : IRequestHandler<AssignProviderToDispatchCommand, Result>
{
    private readonly IApplicationDbContext _db;
    private readonly IMessagePublisher _publisher;

    public AssignProviderToDispatchCommandHandler(IApplicationDbContext db, IMessagePublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task<Result> Handle(AssignProviderToDispatchCommand request, CancellationToken ct)
    {
        var dispatch = await _db.CallCenterDispatches
            .FirstOrDefaultAsync(d => d.Id == request.DispatchId, ct)
            ?? throw new NotFoundException(nameof(CallCenterDispatch), request.DispatchId);

        var provider = await _db.ServiceProviderProfiles
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == request.ProviderId, ct)
            ?? throw new NotFoundException("ServiceProviderProfile", request.ProviderId);

        dispatch.AssignedProviderId = request.ProviderId;
        dispatch.Status = DispatchStatus.Assigned;
        dispatch.EstimatedArrivalMinutes = request.EstimatedArrivalMinutes;
        dispatch.AssignedAt = DateTime.UtcNow;
        dispatch.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        await _publisher.PublishAsync("enyakin360.notifications", "notification.sms",
            new { PhoneNumber = provider.User.PhoneNumber, Message = $"EnYakin360: Yeni yönlendirme talebi. Müşteri: {dispatch.CustomerName ?? dispatch.CustomerPhoneNumber}" }, ct);

        await _publisher.PublishAsync("enyakin360.notifications", "notification.sms",
            new { PhoneNumber = dispatch.CustomerPhoneNumber, Message = $"EnYakin360: {provider.CompanyName ?? provider.User.FirstName} size yönlendirildi. Tahmini varış: {request.EstimatedArrivalMinutes} dk." }, ct);

        return Result.Success();
    }
}
