using EnYakin360.Application.Common.Interfaces;
using EnYakin360.Domain.Entities;
using EnYakin360.Domain.Enums;
using EnYakin360.Domain.Exceptions;
using EnYakin360.SharedKernel.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EnYakin360.Application.Reviews.Commands;

public record CreateReviewCommand(Guid ServiceHistoryId, int Rating, string? Comment) : IRequest<Result<Guid>>;

public class CreateReviewCommandHandler : IRequestHandler<CreateReviewCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public CreateReviewCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(CreateReviewCommand request, CancellationToken ct)
    {
        var history = await _db.ServiceHistories
            .FirstOrDefaultAsync(h => h.Id == request.ServiceHistoryId, ct)
            ?? throw new NotFoundException(nameof(ServiceHistory), request.ServiceHistoryId);

        if (history.Status != ServiceHistoryStatus.Completed)
            return Result.Failure<Guid>("Yorum yapabilmek için hizmetin tamamlanmış olması gerekir.");

        var isCustomer = history.CustomerId == _currentUser.UserId;
        var isProvider = await _db.ServiceProviderProfiles
            .AnyAsync(p => p.Id == history.ProviderId && p.UserId == _currentUser.UserId, ct);

        if (!isCustomer && !isProvider)
            throw new ForbiddenException();

        var existingReview = await _db.Reviews
            .AnyAsync(r => r.ServiceHistoryId == request.ServiceHistoryId && r.ReviewerUserId == _currentUser.UserId, ct);

        if (existingReview)
            return Result.Failure<Guid>("Bu hizmet için zaten yorum yapmışsınız.");

        var review = new Review
        {
            Id = Guid.NewGuid(),
            ServiceHistoryId = request.ServiceHistoryId,
            ReviewerUserId = _currentUser.UserId!.Value,
            TargetUserId = isCustomer ? (await _db.ServiceProviderProfiles.FirstAsync(p => p.Id == history.ProviderId, ct)).UserId : history.CustomerId,
            ReviewerRole = isCustomer ? ReviewerRole.Customer : ReviewerRole.ServiceProvider,
            Rating = request.Rating,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync(ct);

        return Result.Success(review.Id);
    }
}
