using EnYakin360.Application.ServiceProviders.Commands;
using EnYakin360.Application.ServiceProviders.Queries;
using MediatR;

namespace EnYakin360.WebApi.Endpoints;

public static class ProviderEndpoints
{
    public static void MapProviderEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/providers").WithTags("Providers");

        group.MapGet("/nearby", async (int? categoryId, double lat, double lng,
            double? radius, string? sortBy, int? page, int? pageSize, ISender sender) =>
        {
            var query = new GetNearbyProvidersQuery(categoryId, lat, lng,
                radius ?? 50, sortBy ?? "distance", page ?? 1, pageSize ?? 20);
            return Results.Ok(await sender.Send(query));
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            return Results.Ok(await sender.Send(new GetProviderByIdQuery(id)));
        });

        group.MapPut("/location", async (UpdateLocationCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
        }).RequireAuthorization(policy => policy.RequireRole("ServiceProvider"));
    }
}
