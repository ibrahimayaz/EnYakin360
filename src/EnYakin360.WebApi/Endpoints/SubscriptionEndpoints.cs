using EnYakin360.Application.Subscriptions.Queries;
using MediatR;

namespace EnYakin360.WebApi.Endpoints;

public static class SubscriptionEndpoints
{
    public static void MapSubscriptionEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/subscriptions").WithTags("Subscriptions");

        group.MapGet("/plans", async (ISender sender) =>
        {
            return Results.Ok(await sender.Send(new GetPlansQuery()));
        });
    }
}
