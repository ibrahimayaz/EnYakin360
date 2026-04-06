using EnYakin360.Application.Listings.Commands;
using EnYakin360.Application.Listings.Queries;
using MediatR;

namespace EnYakin360.WebApi.Endpoints;

public static class ListingEndpoints
{
    public static void MapListingEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/listings").WithTags("Listings");

        group.MapPost("/customer-request", async (CreateCustomerListingCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess ? Results.Created($"/api/listings/{result.Value}", result) : Results.BadRequest(result);
        }).RequireAuthorization();

        group.MapPost("/capacity", async (CreateCapacityListingCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess ? Results.Created($"/api/listings/{result.Value}", result) : Results.BadRequest(result);
        }).RequireAuthorization(policy => policy.RequireRole("ServiceProvider"));

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            return Results.Ok(await sender.Send(new GetListingByIdQuery(id)));
        });
    }
}
