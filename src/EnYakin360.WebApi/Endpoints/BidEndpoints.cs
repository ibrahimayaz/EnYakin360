using EnYakin360.Application.Bids.Commands;
using MediatR;

namespace EnYakin360.WebApi.Endpoints;

public static class BidEndpoints
{
    public static void MapBidEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/bids").WithTags("Bids");

        group.MapPost("/", async (PlaceBidCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess ? Results.Created($"/api/bids/{result.Value}", result) : Results.BadRequest(result);
        }).RequireAuthorization(policy => policy.RequireRole("ServiceProvider"));

        group.MapPost("/{id:guid}/accept", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new AcceptBidCommand(id));
            return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
        }).RequireAuthorization();
    }
}
