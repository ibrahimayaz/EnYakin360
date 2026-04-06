using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace EnYakin360.Infrastructure.Hubs;

[Authorize]
public class LocationHub : Hub
{
    public async Task UpdateLocation(double latitude, double longitude)
    {
        var userId = Context.UserIdentifier;
        await Clients.Group($"tracking:{userId}").SendAsync("LocationUpdated", new
        {
            UserId = userId,
            Latitude = latitude,
            Longitude = longitude,
            Timestamp = DateTime.UtcNow
        });
    }

    public async Task SubscribeToLocation(string targetUserId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"tracking:{targetUserId}");
    }

    public async Task UnsubscribeFromLocation(string targetUserId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"tracking:{targetUserId}");
    }
}
