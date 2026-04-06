using EnYakin360.Application.Admin.Commands;
using EnYakin360.Application.Admin.Queries;
using MediatR;

namespace EnYakin360.WebApi.Endpoints;

public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/admin")
            .WithTags("Admin")
            .RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"));

        group.MapGet("/dashboard", async (ISender sender) =>
        {
            return Results.Ok(await sender.Send(new GetDashboardQuery()));
        });

        group.MapPost("/providers/{id:guid}/approve", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new ApproveProviderCommand(id));
            return result.IsSuccess ? Results.Ok(result) : Results.BadRequest(result);
        });
    }
}
