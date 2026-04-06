using EnYakin360.Application.Reviews.Commands;
using MediatR;

namespace EnYakin360.WebApi.Endpoints;

public static class ReviewEndpoints
{
    public static void MapReviewEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/reviews").WithTags("Reviews");

        group.MapPost("/", async (CreateReviewCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess ? Results.Created($"/api/reviews/{result.Value}", result) : Results.BadRequest(result);
        }).RequireAuthorization();
    }
}
