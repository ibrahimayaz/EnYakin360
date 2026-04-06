using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Entities;
using EnYakin360.Domain.Enums;
using EnYakin360.SharedKernel.DTOs;
using MediatR;

namespace EnYakin360.Application.CallCenter.Commands;

public record CreateDispatchCommand(
    string CustomerPhoneNumber, string? CustomerName, Guid? CustomerUserId,
    int CategoryId, int CityId, int? DistrictId, double? Latitude, double? Longitude, string? Notes) : IRequest<Result<Guid>>;

public class CreateDispatchCommandHandler : IRequestHandler<CreateDispatchCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public CreateDispatchCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(CreateDispatchCommand request, CancellationToken ct)
    {
        var dispatch = new CallCenterDispatch
        {
            Id = Guid.NewGuid(),
            OperatorUserId = _currentUser.UserId!.Value,
            CustomerPhoneNumber = request.CustomerPhoneNumber,
            CustomerName = request.CustomerName,
            CustomerUserId = request.CustomerUserId,
            CategoryId = request.CategoryId,
            CityId = request.CityId,
            DistrictId = request.DistrictId,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Status = DispatchStatus.Pending,
            Notes = request.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _db.CallCenterDispatches.Add(dispatch);
        await _db.SaveChangesAsync(ct);

        return Result.Success(dispatch.Id);
    }
}
